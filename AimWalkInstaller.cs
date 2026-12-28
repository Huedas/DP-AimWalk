using System;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Collections.Generic;
public static class AimWalkInstaller {
    [DllImport("kernel32.dll", SetLastError=true)] static extern IntPtr OpenProcess(uint access,bool inherit,int pid);
    [DllImport("kernel32.dll", SetLastError=true)] static extern bool CloseHandle(IntPtr h);
    [DllImport("kernel32.dll", SetLastError=true)] static extern bool ReadProcessMemory(IntPtr p,IntPtr addr,byte[] data,IntPtr n,out IntPtr read);
    [DllImport("kernel32.dll", SetLastError=true)] static extern bool WriteProcessMemory(IntPtr p,IntPtr addr,byte[] data,IntPtr n,out IntPtr written);
    [DllImport("kernel32.dll", SetLastError=true)] static extern IntPtr VirtualAllocEx(IntPtr p,IntPtr addr,IntPtr n,uint allocation,uint protection);
    [DllImport("kernel32.dll", SetLastError=true)] static extern bool VirtualProtectEx(IntPtr p,IntPtr addr,IntPtr n,uint protection,out uint old);
    [DllImport("kernel32.dll", SetLastError=true)] static extern bool FlushInstructionCache(IntPtr p,IntPtr addr,IntPtr n);
    [DllImport("kernel32.dll", SetLastError=true)] static extern IntPtr OpenThread(uint access,bool inherit,uint threadId);
    [DllImport("kernel32.dll", SetLastError=true)] static extern uint SuspendThread(IntPtr thread);
    [DllImport("kernel32.dll", SetLastError=true)] static extern uint ResumeThread(IntPtr thread);
    const uint Site=0x52f4f3;
    const int MarkerOffset=430, HwndOffset=117;
    static readonly byte[] Original={0xe8,0x48,0xfa,0xfc,0xff};
    static readonly byte[] Marker=Encoding.ASCII.GetBytes("DP_AIMWALK_01");
    static IntPtr Ptr(uint n) { return new IntPtr((long)n); }
    static Exception Error(string action) {return new Exception(action+" failed (Win32 "+Marshal.GetLastWin32Error()+")");}
    static bool Equal(byte[] a,byte[] b) {
        if(a.Length!=b.Length)return false;
        for(int i=0;i<a.Length;i++)if(a[i]!=b[i])return false;
        return true;
    }
    static byte[] Read(IntPtr p,uint addr,int n) {
        byte[] b=new byte[n];IntPtr count;
        if(!ReadProcessMemory(p,Ptr(addr),b,new IntPtr(n),out count)||count.ToInt64()!=n)throw Error("ReadProcessMemory");
        return b;
    }
    static void Write(IntPtr p,uint addr,byte[] data) {
        IntPtr count;
        if(!WriteProcessMemory(p,Ptr(addr),data,new IntPtr(data.Length),out count)||count.ToInt64()!=data.Length)throw Error("WriteProcessMemory");
    }
    static void Flush(IntPtr p,uint addr,int length) {
        if(!FlushInstructionCache(p,Ptr(addr),new IntPtr(length)))throw Error("FlushInstructionCache");
    }
    static bool IsOurs(IntPtr p,byte[] bytes) {
        if(bytes[0]!=0xe8)return false;
        uint target=unchecked(Site+5+BitConverter.ToUInt32(bytes,1));
        if(target>uint.MaxValue-MarkerOffset)return false;
        try{return Equal(Read(p,target+MarkerOffset,Marker.Length),Marker);}catch{return false;}
    }
    static void Patch(IntPtr p,Process proc,byte[] before,byte[] after) {
        List<IntPtr> suspended=new List<IntPtr>();
        try {
            proc.Refresh();
            foreach(ProcessThread t in proc.Threads) {
                IntPtr h=OpenThread(2,false,(uint)t.Id);
                if(h==IntPtr.Zero)throw Error("OpenThread");
                if(SuspendThread(h)==uint.MaxValue) {CloseHandle(h);throw Error("SuspendThread");}
                suspended.Add(h);
            }
            if(!Equal(Read(p,Site,5),before))throw new Exception("Hook bytes changed before install; stopped.");
            uint old;
            if(!VirtualProtectEx(p,Ptr(Site),new IntPtr(5),0x40,out old))throw Error("VirtualProtectEx");
            try {
                try{Write(p,Site,after);Flush(p,Site,5);}
                catch{Write(p,Site,before);Flush(p,Site,5);throw;}
            }finally {
                uint ignored;
                VirtualProtectEx(p,Ptr(Site),new IntPtr(5),old,out ignored);
            }
        }finally {
            for(int i=suspended.Count-1;i>=0;i--){ResumeThread(suspended[i]);CloseHandle(suspended[i]);}
        }
    }
    public static string Run(int pid,long moduleBase,long window,string path,bool remove) {
        if(moduleBase!=0x400000)throw new Exception("Unexpected image base, no patch applied.");
        Process proc=Process.GetProcessById(pid);
        IntPtr p=OpenProcess(0x0438,false,pid);
        if(p==IntPtr.Zero)throw Error("OpenProcess");
        try {
            byte[] current=Read(p,Site,5);
            if(remove) {
                if(Equal(current,Original))return "Already disabled.";
                if(!IsOurs(p,current))throw new Exception("Unknown hook at target; refusing to overwrite.");
                Patch(p,proc,current,Original);
                return "Disabled. Original call restored. Restart game to release the unused trampoline.";
            }
            if(IsOurs(p,current))return "Already enabled. Restart game or use Disable_AimWalk.cmd to reset.";
            if(!Equal(current,Original))throw new Exception("Unexpected bytes at target. Existing patch left untouched.");
            if(window==0)throw new Exception("Game window not found. Enter gameplay first.");
            byte[] code=File.ReadAllBytes(path);
            byte[] tag=new byte[Marker.Length];
            if(code.Length!=443)throw new Exception("Invalid hook payload length.");
            Buffer.BlockCopy(code,MarkerOffset,tag,0,tag.Length);
            if(!Equal(tag,Marker)||BitConverter.ToUInt32(code,HwndOffset)!=0x13572468)
                throw new Exception("Invalid hook payload.");
            Buffer.BlockCopy(BitConverter.GetBytes(unchecked((uint)window)),0,code,HwndOffset,4);
            IntPtr remote=VirtualAllocEx(p,IntPtr.Zero,new IntPtr(code.Length),0x3000,0x04);
            if(remote==IntPtr.Zero)throw Error("VirtualAllocEx");
            long raw=remote.ToInt64();
            if(raw<=0||raw>uint.MaxValue)throw new Exception("Invalid remote address.");
            uint address=(uint)raw;
            Write(p,address,code);
            if(!Equal(Read(p,address,code.Length),code))throw new Exception("Payload verification failed.");
            uint ignored;
            if(!VirtualProtectEx(p,remote,new IntPtr(code.Length),0x20,out ignored))throw Error("Protect payload");
            Flush(p,address,code.Length);
            byte[] patch=new byte[5];patch[0]=0xe8;
            Buffer.BlockCopy(BitConverter.GetBytes(unchecked(address-(Site+5))),0,patch,1,4);
            Patch(p,proc,Original,patch);
            return "Enabled. Return to the game. Disable with the included CMD or restart DP.";
        }finally{CloseHandle(p);}
    }
}

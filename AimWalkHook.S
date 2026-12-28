.intel_syntax noprefix
.code32
.section .text
.global start
start:
    pushfd
    pushad
    mov esi, ecx
    test esi, esi
    jz done
    cmp dword ptr [esi], 0x7767fc
    jne done
    mov ebx, [esi+0x654]
    cmp ebx, 20
    jb done
    cmp ebx, 35
    ja done
    cmp byte ptr [esi+0xa68], 0
    jne done
    # Do not double native movement. Prior-frame position is updated later by the game.
    mov eax, [esi+0x58]
    cmp eax, [esi+0x3b0]
    jne done
    mov eax, [esi+0x60]
    cmp eax, [esi+0x3b8]
    jne done
    # Preserve the game's FPU/SSE context across API calls and our math.
    mov ebp, esp
    sub esp, 576
    and esp, -16
    fxsave [esp]
    fninit
    mov edi, esp
    call dword ptr [0x76e244]
    cmp eax, 0x13572468
    jne float_done
    # Original pistol group: only fill gaps while firing (do not change normal aim walking).
    cmp ebx, 26
    jae keys
    push 1
    call dword ptr [0x76e248]
    test ax,0x8000
    jz float_done
keys:
    xor ebx,ebx
    push 0x57
    call dword ptr [0x76e248]
    test ax,0x8000
    jz no_w
    inc ebx
no_w:
    push 0x53
    call dword ptr [0x76e248]
    test ax,0x8000
    jz no_s
    dec ebx
no_s:
    mov [edi+512],ebx
    xor ebx,ebx
    push 0x41
    call dword ptr [0x76e248]
    test ax,0x8000
    jz no_a
    inc ebx
no_a:
    push 0x44
    call dword ptr [0x76e248]
    test ax,0x8000
    jz no_d
    dec ebx
no_d:
    mov [edi+516],ebx
    or ebx,[edi+512]
    jz float_done
    # delta normalized by game frame scale (60 ticks/sec); cap abnormal frame gaps
    mov eax, [0x14affe0]
    test eax,eax
    jle float_done
    cmp eax, 0x40800000
    ja float_done
    mov dword ptr [edi+520],0x3e99999a # 0.3 units per 60 Hz tick
    fld dword ptr [0x14affe0]
    fmul dword ptr [edi+520]
    cmp dword ptr [edi+512],0
    je speed_ready
    cmp dword ptr [edi+516],0
    je speed_ready
    mov dword ptr [edi+520],0x3f3504f3 # 1/sqrt(2)
    fmul dword ptr [edi+520]
speed_ready:
    fstp dword ptr [edi+520]
    fld dword ptr [esi+0x7c]
    fsincos
    fstp dword ptr [edi+524] # cos
    fstp dword ptr [edi+528] # sin
    # dx = forward*sin + left*cos
    fild dword ptr [edi+512]
    fmul dword ptr [edi+528]
    fild dword ptr [edi+516]
    fmul dword ptr [edi+524]
    faddp st(1),st(0)
    fmul dword ptr [edi+520]
    fadd dword ptr [esi+0x58]
    fstp dword ptr [esi+0x58]
    # dz = forward*cos - left*sin
    fild dword ptr [edi+512]
    fmul dword ptr [edi+524]
    fild dword ptr [edi+516]
    fmul dword ptr [edi+528]
    fsubp st(1),st(0)
    fmul dword ptr [edi+520]
    fadd dword ptr [esi+0x60]
    fstp dword ptr [esi+0x60]
float_done:
    fxrstor [edi]
    mov esp,ebp
done:
    popad
    popfd
    push 0x4fef40
    ret
    .ascii "DP_AIMWALK_01"

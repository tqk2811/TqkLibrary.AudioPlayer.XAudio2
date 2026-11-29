# Backlog

### [Vừa] `OnVoiceError` free buffer context, nguy cơ double free với `OnBufferEnd`

- **Vấn đề**: cả `OnVoiceError` và `OnBufferEnd` đều `free(pBufferContext)`; buffer đang xử lý khi voice lỗi vẫn kết thúc bằng `OnBufferEnd` nên cùng con trỏ có thể bị free hai lần.
- **Vị trí**: `src/TqkLibrary.AudioPlayer.XAudio2.Native/XAudio2VoiceCallback.cpp` (hàm `OnBufferEnd`, `OnVoiceError`)
- **Vì sao**: hỏng heap khi thiết bị audio lỗi (rút tai nghe…). Chỉ nên free ở `OnBufferEnd`.
- **Ngày ghi**: 2026-11-30

### [Vừa] Lấy mã lỗi bằng P/Invoke trực tiếp `Kernel32.GetLastError`

- **Vấn đề**: native ghi HRESULT bằng `SetLastError(hr)`, C# đọc bằng P/Invoke thẳng `GetLastError` thay vì `SetLastError = true` + `Marshal.GetLastWin32Error()`; runtime có thể ghi đè last-error giữa hai lần gọi.
- **Vị trí**: `src/TqkLibrary.AudioPlayer.XAudio2/NativeWrapper.cs:35-36`, dùng ở `XAudio2Engine.cs:19`, `XAudio2MasterVoice.cs:33`, `XAudio2SourceVoice.cs:30`
- **Vì sao**: HRESULT báo trong exception không đáng tin.
- **Ngày ghi**: 2026-11-30

### [Vừa] Static ctor `SetDllDirectory` chỉ có ở build DEBUG

- **Vấn đề**: khối nạp `runtimes\win-*\native` cho .NET Framework nằm trong `#if DEBUG`, dùng `Assembly.GetEntryAssembly()!` (null với một số host) và ném trong static ctor.
- **Vị trí**: `src/TqkLibrary.AudioPlayer.XAudio2/NativeWrapper.cs:15-33`
- **Vì sao**: Debug/Release tìm DLL khác nhau; ném trong static ctor thành `TypeInitializationException` vĩnh viễn.
- **Ngày ghi**: 2026-11-30

### [Thấp] Engine không theo dõi master voice; không chặn dùng sau Dispose

- **Vấn đề**: `XAudio2MasterVoice` tự huỷ source voice con, nhưng `XAudio2Engine.Dispose` không huỷ master voice còn sống; mọi hàm sau `Dispose` truyền `IntPtr.Zero` và trả `false`/NaN thay vì `ObjectDisposedException`.
- **Vị trí**: `src/TqkLibrary.AudioPlayer.XAudio2/XAudio2Engine.cs:30-34`, `src/TqkLibrary.AudioPlayer.XAudio2/XAudio2SourceVoice.cs:50-122`
- **Vì sao**: thứ tự huỷ phụ thuộc người dùng; lỗi vòng đời bị che.
- **Ngày ghi**: 2026-11-30

### [Thấp] `GetChannelVolumes` không giải phóng `GCHandle` trong `finally`

- **Vấn đề**: `GCHandle.Alloc(..., Pinned)` rồi `handle.Free()` không nằm trong `try/finally`; có thể thay bằng truyền thẳng `float[]` (`[Out]`).
- **Vị trí**: `src/TqkLibrary.AudioPlayer.XAudio2/XAudio2SourceVoice.cs:66-74`
- **Vì sao**: exception giữa chừng để mảng bị pin vĩnh viễn.
- **Ngày ghi**: 2026-11-30

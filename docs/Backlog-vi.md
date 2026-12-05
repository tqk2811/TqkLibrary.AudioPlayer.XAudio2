# Backlog

### [Vừa] Static ctor `SetDllDirectory` chỉ có ở build DEBUG

- **Vấn đề**: khối nạp `runtimes\win-*\native` cho .NET Framework nằm trong `#if DEBUG`. Phần `GetEntryAssembly()!` và ném trong static ctor đã sửa (2026-12-06); còn lại cần user quyết có bật khối này cho cả Release không (đổi cách tìm DLL của bản NuGet).
- **Vị trí**: `src/TqkLibrary.AudioPlayer.XAudio2/NativeWrapper.cs:15-37`
- **Vì sao**: Debug/Release tìm DLL khác nhau.
- **Ngày ghi**: 2026-11-30

### [Thấp] Engine không theo dõi master voice; không chặn dùng sau Dispose

- **Vấn đề**: `XAudio2MasterVoice` tự huỷ source voice con, nhưng `XAudio2Engine.Dispose` không huỷ master voice còn sống; mọi hàm sau `Dispose` truyền `IntPtr.Zero` và trả `false`/NaN thay vì `ObjectDisposedException`. (Ghi chú 2026-12-06: không phải use-after-free vì native master/source voice giữ `ComPtr<IXAudio2>` riêng; đổi sang ném `ObjectDisposedException` là thay đổi hành vi công khai, cần user quyết.)
- **Vị trí**: `src/TqkLibrary.AudioPlayer.XAudio2/XAudio2Engine.cs:30-34`, `src/TqkLibrary.AudioPlayer.XAudio2/XAudio2SourceVoice.cs:50-122`
- **Vì sao**: thứ tự huỷ phụ thuộc người dùng; lỗi vòng đời bị che.
- **Ngày ghi**: 2026-11-30

### [Thấp] `GetChannelVolumes` không giải phóng `GCHandle` trong `finally`

- **Vấn đề**: `GCHandle.Alloc(..., Pinned)` rồi `handle.Free()` không nằm trong `try/finally`; có thể thay bằng truyền thẳng `float[]` (`[Out]`).
- **Vị trí**: `src/TqkLibrary.AudioPlayer.XAudio2/XAudio2SourceVoice.cs:66-74`
- **Vì sao**: exception giữa chừng để mảng bị pin vĩnh viễn.
- **Ngày ghi**: 2026-11-30

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TqkLibrary.AudioPlayer.XAudio2
{
    public class XAudio2MasterVoice : IDisposable
    {
        readonly XAudio2Engine _engine;
        readonly List<XAudio2SourceVoice> _sourceVoices = new List<XAudio2SourceVoice>();
        IntPtr _pointer = IntPtr.Zero;
        internal IntPtr Pointer { get { return _pointer; } }
        public float Volume
        {
            get
            {
                float volume = float.NaN;
                NativeWrapper.XAudio2MasterVoice_GetVolume(_pointer, ref volume);
                return volume;
            }
            set
            {
                NativeWrapper.XAudio2MasterVoice_SetVolume(_pointer, value);
            }
        }
        internal XAudio2MasterVoice(XAudio2Engine engine, int nb_channels, int sample_rate, string? deviceId = null)
        {
            this._engine = engine ?? throw new ArgumentNullException(nameof(engine));
            _pointer = NativeWrapper.XAudio2MasterVoice_Alloc(engine.Pointer, deviceId, nb_channels, sample_rate);
            if (_pointer == IntPtr.Zero)
                throw new ApplicationException($"Create and load {nameof(XAudio2MasterVoice)} failed (last error : 0x{System.Runtime.InteropServices.Marshal.GetLastWin32Error():X8})");
        }
        ~XAudio2MasterVoice()
        {
            Dispose(false);
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        void Dispose(bool disposing)
        {
            if (_pointer != IntPtr.Zero)
            {
                // XAudio2 requires source voices to be destroyed before the mastering voice.
                lock (_sourceVoices)
                {
                    // Iterate a snapshot and clear first: each sv.Dispose() calls UntrackSourceVoice,
                    // which removes it from _sourceVoices. Mutating the list mid-foreach throws
                    // "Collection was modified"; clearing up front makes that Remove a harmless no-op.
                    var snapshot = _sourceVoices.ToArray();
                    _sourceVoices.Clear();
                    foreach (var sv in snapshot)
                        sv.Dispose();
                }
                NativeWrapper.XAudio2MasterVoice_Free(ref _pointer);
            }
        }

        internal void TrackSourceVoice(XAudio2SourceVoice sourceVoice)
        {
            lock (_sourceVoices)
                _sourceVoices.Add(sourceVoice);
        }

        internal void UntrackSourceVoice(XAudio2SourceVoice sourceVoice)
        {
            lock (_sourceVoices)
                _sourceVoices.Remove(sourceVoice);
        }

        public bool SetVolume(float volume)
        {
            return NativeWrapper.XAudio2MasterVoice_SetVolume(_pointer, volume);
        }

        /// <summary>
        /// Create a source voice with specified PCM audio format
        /// </summary>
        /// <param name="channels">Number of channels</param>
        /// <param name="sampleRate">Sample rate in Hz</param>
        /// <param name="bitsPerSample">Bits per sample (8, 16, 32, 64)</param>
        /// <param name="wFormatTag">WAVE format tag (e.g. WAVE_FORMAT_PCM, WAVE_FORMAT_IEEE_FLOAT)</param>
        /// <returns></returns>
        public XAudio2SourceVoice CreateSourceVoice(int channels, int sampleRate, int bitsPerSample, WaveFormatTag wFormatTag)
        {
            var sv = new XAudio2SourceVoice(this, channels, sampleRate, bitsPerSample, wFormatTag);
            TrackSourceVoice(sv);
            return sv;
        }
    }
}

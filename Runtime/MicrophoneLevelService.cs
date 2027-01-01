using System;
using UnityEngine;
using Vurst.PluginSdk;

namespace Vurst.Audio
{
    /// <summary>Official local audio provider. No network or persisted recordings.</summary>
    public sealed class MicrophoneLevelService : IAudioLevelService
    {
        readonly float[] _samples = new float[256];
        readonly ServicePipeline<float> _pipeline;
        AudioClip _clip;
        string _device;
        bool _disposed;
        public ServiceDescriptor Descriptor { get; } = new ServiceDescriptor("vurst.audio.microphone",new Version(0,1,0),new Version(0,1,0),"audio.level");
        public bool IsRunning => _clip != null;
        public MicrophoneLevelService(ServicePipeline<float> pipeline = null)
        {
            _pipeline = pipeline ?? new ServicePipeline<float>(new[] { new PipelineStage<float>("normalize",Mathf.Clamp01) });
        }
        public bool TryStart()
        {
            if (_disposed) throw new ObjectDisposedException(nameof(MicrophoneLevelService));
            if (IsRunning) return true;
            if (Microphone.devices.Length == 0) return false;
            _device = Microphone.devices[0];
            _clip = Microphone.Start(_device,true,1,44100);
            return _clip != null;
        }
        public bool TryReadLevel(out float normalizedLevel)
        {
            normalizedLevel = 0;
            if (!_clip) return false;
            int position = Microphone.GetPosition(_device);
            if (position < _samples.Length || !_clip.GetData(_samples,position-_samples.Length)) return false;
            float sum = 0;
            foreach(var sample in _samples) sum += sample * sample;
            normalizedLevel = Mathf.Clamp01(_pipeline.Execute(Mathf.Sqrt(sum/_samples.Length)));
            return true;
        }
        public void Stop()
        {
            if (_clip) { Microphone.End(_device); UnityEngine.Object.Destroy(_clip); }
            _clip = null;
        }
        public void Dispose() { if (_disposed) return; Stop(); _disposed = true; }
    }
}

using System;
using Android.Media;
using System.Threading;
using System.Linq;
using System.Collections;
using Android.OS;
using Android.Content.PM;

namespace MusicTrainer2
{
	public class Audio_Capture_Platform : IAudio_Capture
	{
        bool _Gathering_Raw_Data;
        bool _Audio_Recording_Started = false;

        Queue _Buffer_Queue = new Queue();
        int _Audio_Buffer_Size;

        string _Error_Text = "";
        const string _Error_Not_Able_To_Create_Audio_Recorder = "Not able to create Audio Recorder object";
		const string _Error_Audio_Recorder_Not_Initialized = "Audio Recorder not initialized - please review permissions to ensure this application is allowed to Record Audio";
		const string _Error_Not_Able_To_Start_Audio_Recorder = "Not able to start Audio Recorder -> ";
		const string _Error_Trying_To_Stop_Audio_Recorder_When_Object_Is_Null = "Trying to stop the Audio Recorder when the object is null";
		const string _Error_Not_Able_To_Determine_Buffer_Size = "Not able to determine buffer size";
		const string _Error_No_Audio_Parameters_Passed = "No audio parameters were passed";

        AudioRecord _Audio_Recorder;
        Audio_Parameters _Audio_Parameters;

		class Timer_State
		{
            public Timer _Timer;
		}

        TimerCallback _Timer_Delegate;
        Timer_State _Timer_State;

        public int Get_Audio_Buffer_Size()
        {
            return _Audio_Buffer_Size;
        }

        public void Stop()
        {
            Pause();
        }

        public string Get_App_Version()
        {
            var context = global::Android.App.Application.Context;
            PackageManager manager = context.PackageManager;
            PackageInfo info = manager.GetPackageInfo(context.PackageName, 0);
            return info.VersionName;
        }

        public bool IsStarted()
        {
            return _Audio_Recording_Started;
        }

		public void On_Periodic_Notification(object state)
		{
            const bool mLocal_Debug = false;

            if (_Gathering_Raw_Data)
                return;

            try
            {
				if (!_Gathering_Raw_Data)
				{
					_Gathering_Raw_Data = true;

                    System.Diagnostics.Debug.WriteLineIf(mLocal_Debug, string.Format("Reading audio data at {0} with a buffer size of {1}", DateTime.Now, _Audio_Buffer_Size));

					var mRead_Buffer = new short[_Audio_Buffer_Size+1];
					int mBytes_Read = _Audio_Recorder.Read(mRead_Buffer, 0, mRead_Buffer.Length-1);

                    System.Diagnostics.Debug.WriteLineIf(mLocal_Debug, string.Format("{0} bytes read, buffer size  is {1} ", mBytes_Read, _Audio_Buffer_Size));

					if ((mBytes_Read > 0))
					{
						int mMax_Value = mRead_Buffer.Max();
						if (mMax_Value >= _Audio_Parameters._Audio_Threshold)
						{
							mRead_Buffer[_Audio_Buffer_Size] = (short)mBytes_Read;
							_Buffer_Queue.Enqueue(mRead_Buffer);
						}
					}

					_Gathering_Raw_Data = false;
				}
			}
            catch
            {
                System.Diagnostics.Debug.WriteLine("Something failed....");
            }
		}

		void Set_Error(string text)
		{
			_Gathering_Raw_Data = false;
			_Error_Text = text;
		}

		public bool Has_Fatal_Error()
		{
			return false;
		}

        public bool IsSimulator()
		{
			if (Build.Fingerprint != null)
			{
				if (Build.Fingerprint.Contains("vbox") ||
					Build.Fingerprint.Contains("vsemu"))
					return true;
			}

			return false;
		}

		public bool Has_Error()
		{
			return (_Error_Text.Length != 0);
		}

		public string Get_Error_Text()
		{
			return _Error_Text;
		}

        public int Available_Data_Packets()
        {
            return _Buffer_Queue.Count;
        }

		public bool Has_Audio_Data_For_Evaluation()
		{
            System.Diagnostics.Debug.WriteLineIf(_Buffer_Queue.Count > 0, string.Format("We have {0} data packets for evaluation", _Buffer_Queue.Count));
			return (_Buffer_Queue.Count > 0);
		}

		public double[] Get_Audio_Data()
		{
			var mRaw_Data = (short[])_Buffer_Queue.Dequeue();
			var mDouble_Data = new double[mRaw_Data[mRaw_Data.Length-1]];

			for (int i = 0; i < mDouble_Data.Length; i++)
				mDouble_Data[i] = mRaw_Data[i];

			return mDouble_Data;
		}

		public void Clear_Audio_Data()
		{
			_Buffer_Queue.Clear();
		}

		public void Start(Audio_Parameters pAudio_Data)
		{
			if (pAudio_Data == null)
			{
				Set_Error(_Error_No_Audio_Parameters_Passed);
				return;
			}

			_Audio_Parameters = pAudio_Data;

			_Gathering_Raw_Data = false;
			_Audio_Recording_Started = false;

			_Audio_Buffer_Size = AudioRecord.GetMinBufferSize(_Audio_Parameters._Sampling_Rate, ChannelIn.Mono, Encoding.Pcm16bit);

			if (_Audio_Buffer_Size < 1)
			{
				Set_Error(_Error_Not_Able_To_Determine_Buffer_Size);
				return;
			}

			_Audio_Recorder = new AudioRecord(AudioSource.Default, _Audio_Parameters._Sampling_Rate, ChannelIn.Mono, Encoding.Pcm16bit, _Audio_Buffer_Size);

			if (_Audio_Recorder == null)
			{
				Set_Error(_Error_Not_Able_To_Create_Audio_Recorder);
				return;
			}

			if (_Audio_Recorder.State != State.Initialized)
			{
				Set_Error(_Error_Audio_Recorder_Not_Initialized);
				return;
			}

			try
			{
				_Audio_Recorder.StartRecording();
				_Audio_Recording_Started = true;
			}
			catch (Exception e)
			{
				Set_Error(_Error_Not_Able_To_Start_Audio_Recorder + e);
				_Audio_Recorder.Stop();
			}

			_Timer_State = new Timer_State();
			_Timer_Delegate = new TimerCallback(On_Periodic_Notification);

            Start_Timer();
		}

		public void Re_Start()
		{
			Start_Timer();
		}

		public void Pause()
		{
			Stop_Timer();
            _Buffer_Queue.Clear();
		}

		public void Start_Timer()
		{
            const bool mLocal_Debug = false;
			_Buffer_Queue.Clear();

            const int mSample_Frequency = 50;

			var mTimer = new Timer(_Timer_Delegate, _Timer_State, mSample_Frequency, mSample_Frequency);

            System.Diagnostics.Debug.WriteLineIf(mLocal_Debug, string.Format("Timer kicked off with a cycle of {0:N0} milliseconds ", mSample_Frequency));

			_Timer_State._Timer = mTimer;
		}

		public void Stop_Timer()
		{
			if (_Timer_State != null)
				if (_Timer_State._Timer != null)
					_Timer_State._Timer.Dispose();
		}
	}
}

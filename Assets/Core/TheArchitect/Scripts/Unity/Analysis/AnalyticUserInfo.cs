using System;
using System.Runtime.Serialization;

using TheArchitect.Model;

namespace TheArchitect.Unity
{
    public class AnalyticUserInfo : AbstractDataSerializable<AnalyticUserInfo>
    {
        public readonly BindingData<bool> IsFirstRun;
        public readonly BindingData<long> FirstTimeOpen;
        public readonly BindingData<long> LastTimeOpen;
        public readonly BindingData<int> TotalDayUseContinuously;
        public readonly BindingData<int> TotalDayUsedInLifecycle;
        public readonly BindingData<int> TotalTimeUsedInToday;

        protected AnalyticUserInfo(SerializationInfo info, StreamingContext context) : base(info, context) { }
        public AnalyticUserInfo() => IsFirstRun.Value = true;

        protected override void Initialize()
        {
            IsFirstRun.RegisterNotifyOnChanged(value => Serializable());
            FirstTimeOpen.RegisterNotifyOnChanged(value => Serializable());
            LastTimeOpen.RegisterNotifyOnChanged(value => Serializable());
            TotalDayUseContinuously.RegisterNotifyOnChanged(value => Serializable());
            TotalDayUsedInLifecycle.RegisterNotifyOnChanged(value => Serializable());
            TotalTimeUsedInToday.RegisterNotifyOnChanged(value => Serializable());
        }

        public DateTime FirstTimeOpenToDateTime => new DateTime(FirstTimeOpen.Value);

        public DateTime LastTimeOpenToDateTime => new DateTime(LastTimeOpen.Value);
    }
}

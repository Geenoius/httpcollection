using System;
using System.Net.Mail;

using Hangfire.Common;
using Hangfire.States;
using Hangfire.Storage;

using HttpCollection.Common;

namespace HttpCollection.Attributes
{
    public class LogFailureHangfireAttribute : JobFilterAttribute, IApplyStateFilter
    {
        public void OnStateApplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
        {
            var errorMsg = string.Empty;
            var failedState = context.NewState as FailedState;
            var deleteState = context.NewState as DeletedState;
            if (failedState != null)
            {
                errorMsg =
                    $"JobId:{context.BackgroundJob.Id},failedAt(UTC):{failedState.FailedAt},message:{failedState.Exception.Message}";
            }
            else if (deleteState != null)
            {
                errorMsg =
                    $"JobId:{context.BackgroundJob.Id},deletedAt(UTC):{deleteState.DeletedAt},message:Job deleted after max retries exceeded";
            }

            if (!string.IsNullOrEmpty(errorMsg))
            {
                var x = AppSettings.appConfig("SelfServerUrl");
                Console.WriteLine(x);
                NLogUtil.WriteFileLog(NLog.LogLevel.Error, LogType.Task, "Hangfire任务执行失败", errorMsg);
            }
        }

        public void OnStateUnapplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
        {
        }
    }
}
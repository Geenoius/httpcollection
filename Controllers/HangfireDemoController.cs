using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Hangfire;

using HttpCollection.Attributes;
using HttpCollection.Common;
using HttpCollection.Model;
using Microsoft.AspNetCore.Mvc;

namespace HttpCollection.Controllers
{
    /// <summary>
    /// 测试Hangfire
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class HangfireDemoController
    {
        /// <summary>
        /// 一次性执行任务
        /// </summary>
        [HttpGet]
        public void ExecBgJob()
        {
            BackgroundJob.Enqueue(() => TestBgJob());
        }

        /// <summary>
        /// 添加周期性任务-默认为服务器时区，指定了名字的
        ///<param name="cron">cron表达式</param>
        ///<param name="jobName">job名字，便于同一个方法在不同的节点进行调用</param>
        /// </summary>
        [HttpGet]
        public void AddRecurringJob(string cron,string jobName)
        {
            RecurringJob.AddOrUpdate(jobName, () => TestBgJob(), cron, new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.Local
            });
        }

        /// <summary>
        /// 添加延迟任务执行-单位分钟
        /// </summary>
        /// <param name="minutes"></param>
        [HttpGet]
        public void AddScheduleJob(int minutes)
        {
            BackgroundJob.Schedule(() => TestBgJob(), TimeSpan.FromMinutes(minutes));
        }

        /// <summary>
        /// 嵌套任务，前一个任务完成后在执行后边的任务，队列先后顺序执行
        /// </summary>
        /// <param name="minutes"></param>
        [HttpGet]
        public void AddContinueJob()
        {
            var job1 = BackgroundJob.Enqueue(() => TestBgJobException());
            BackgroundJob.ContinueJobWith(job1, () => TestBgJob()
                , JobContinuationOptions.OnAnyFinishedState);
        }

        /// <summary>
        /// 嵌套任务【多层级】，前一个任务完成后在执行后边的任务，队列先后顺序执行
        /// </summary>
        /// <param name="minutes"></param>
        [HttpGet]
        public void AddContinueJobDynamic()
        {
            var jobs = new List<int> { 1, 2, 3 };
            //通过continuwithjob进行连接
            var preJobId = string.Empty;
            var indexJob = 0;
            foreach (var job in jobs)
            {
                var tmpNo = job;
                if (preJobId == string.Empty && indexJob == 0)
                {
                    preJobId = BackgroundJob.Enqueue(() => TestBgJobHi(tmpNo.ToString()));
                }
                else if (!string.IsNullOrEmpty(preJobId))
                {
                    preJobId = BackgroundJob.ContinueJobWith(preJobId, () => TestBgJobHi(tmpNo.ToString())
                        , JobContinuationOptions.OnAnyFinishedState);
                }

                indexJob++;
            }
        }

        /// <summary>
        /// 嵌套任务【多层级】，前一个任务完成后在执行后边的任务，队列先后顺序执行
        /// </summary>
        /// <param name="minutes"></param>
        [HttpGet]
        public void AddContinueJobDynamicEntity()
        {
            var dicts = new Dictionary<int, List<ApiResponse>>();
            var ls = Enumerable.Range(1, 100).Select(x => new ApiResponse
            {
                code = x,
                msg = "接口测试信息哦" + x
            });
            //批次拆分，25条数据为一个批次
            var batchSize = 25;
            var pageIndex = 1;
            for (int i = 0; i < ls.Count(); i+=batchSize)
            {
                var batch = ls.Skip(i).Take(batchSize);
                dicts.Add(pageIndex, batch.ToList());
                pageIndex++;
            }

            //动态创建任务进行处理
            var preJobId = string.Empty;
            var indexJob = 0;
            foreach (var job in dicts)
            {
                var tmpNo = job;
                if (preJobId == string.Empty && indexJob == 0)
                {
                    preJobId = BackgroundJob.Enqueue(() => TestBgJobHi(tmpNo.Key.ToString()));
                }
                else if (!string.IsNullOrEmpty(preJobId))
                {
                    preJobId = BackgroundJob.ContinueJobWith(preJobId, () => TestBgJobHi(tmpNo.Key.ToString())
                        , JobContinuationOptions.OnlyOnSucceededState);
                }
            
                indexJob++;
            }
            
            //Console.WriteLine(111);
            //
            // var jobs = new List<int> { 1, 2, 3 };
            // //通过continuwithjob进行连接
            // var preJobId = string.Empty;
            // var indexJob = 0;
            // foreach (var job in jobs)
            // {
            //     var tmpNo = job;
            //     if (preJobId == string.Empty && indexJob == 0)
            //     {
            //         preJobId = BackgroundJob.Enqueue(() => TestBgJobHi(tmpNo.ToString()));
            //     }
            //     else if (!string.IsNullOrEmpty(preJobId))
            //     {
            //         preJobId = BackgroundJob.ContinueJobWith(preJobId, () => TestBgJobHi(tmpNo.ToString())
            //             , JobContinuationOptions.OnAnyFinishedState);
            //     }
            //
            //     indexJob++;
            // }
        }

        /// <summary>
        /// 用作任务调度使用
        /// </summary>
        [NonAction]
        [AutomaticRetry(Attempts = 1, OnAttemptsExceeded = AttemptsExceededAction.Delete)]
        [LogFailureHangfire]
        public void TestBgJob()
        {
            Thread.Sleep(2 * 1000);
            Console.WriteLine($"我是一个TestBgJob,{DateTimeOffset.Now.ToUnixTimeMilliseconds()}");
        }

        /// <summary>
        /// 用作任务调度使用
        /// </summary>
        [NonAction]
        public void TestBgJobHi(string hi)
        {
            Thread.Sleep(2 * 1000);
            Console.WriteLine($"我是一个{hi},{DateTimeOffset.Now.ToUnixTimeMilliseconds()}");
        }

        /// <summary>
        /// 用作任务调度使用，即使发生异常的话，后续的任务也会正常执行
        ///  [AutomaticRetry(Attempts = 1,OnAttemptsExceeded = AttemptsExceededAction.Delete)] 这个必须要有，才可以
        /// 实现后续任务的执行
        /// </summary>
        [NonAction]
        [AutomaticRetry(Attempts = 0, OnAttemptsExceeded = AttemptsExceededAction.Delete)]
        [LogFailureHangfire]
        public void TestBgJobException()
        {
            Thread.Sleep(2 * 1000);
            throw new Exception($"error-{DateTimeOffset.Now.ToUnixTimeMilliseconds()}");
        }
        [HttpGet]
        public void TestExceptionLog()
        {
            BackgroundJob.Enqueue(()=> TestBgJobException());
        }
    }
}
using BCDAL;
using BCDB;
using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCBL
{
    public class TaskSchedulingService
    {
        private readonly BaseRepository<App_ScheduledTask> _scheduledTask;
        private readonly BaseRepository<APP_UsersPerSchedueledTask> _userScheduledTask;
        private readonly ActionService _actionService;
        private readonly UserService _userService;

        public TaskSchedulingService(BaseRepository<App_ScheduledTask> scheduledTask, ActionService actionService, BaseRepository<APP_UsersPerSchedueledTask> userScheduledTask, UserService userService)
        {
            _scheduledTask = scheduledTask;
            _actionService = actionService;
            _userScheduledTask = userScheduledTask;
            _userService = userService;

        }

        /// <summary>
        /// הוספת פעולה מתוזמנת - לפי תאריך
        /// https://docs.google.com/document/d/1qHF57JMXbGIauyQo7vu4xdxTrTOIvqzHdmAsLyHY3TQ/edit#bookmark=id.svik2l53pufr
        /// </summary>
        /// <param name="date">תאריך ושעת ביצוע הפעולה</param>
        /// <param name="actionId">קוד הפעולה</param>
        /// <param name="listUsers">רשימת המשתמשים עבורם הפעולה תופעל</param>
        /// <returns></returns>
        public async Task<App_ScheduledTask> AddScheduledTask(DateTime date, int actionId, List<APP_UserPerSchool> listUsers)
        {
            App_ScheduledTask scheduledTask = new App_ScheduledTask()
            {
                ActionId = actionId,
                TaskTime = date   
            };
            _scheduledTask.Add(scheduledTask);
            await _scheduledTask.SaveChangesAsync();
            List<APP_UsersPerSchedueledTask> listUsersPerTask = new List<APP_UsersPerSchedueledTask>();
            listUsers.ForEach(user =>
            {
                listUsersPerTask.Add(new APP_UsersPerSchedueledTask() { UserId = user.IduserPerSchool, ScheduledTaskId = scheduledTask.IdScheduledTask });
            });
            _userScheduledTask.AddRange(listUsersPerTask);
           await _userScheduledTask.SaveChangesAsync();
            // Set the specific date you want to trigger the function on
            //DateTime triggerDate =date;

            //// Calculate the time to wait until the trigger date
            //TimeSpan timeToWait = triggerDate - DateTime.Now;

            //await Task.Delay(timeToWait);

            //// Execute the function
            //await Run();


            return scheduledTask;
        }
        //public bool startRun()
        //{
        //    Run();
        //    return true;
        //}
        /// <summary>
        /// פונקציה שמופעלת כל 5 דקות ובודקת אם יש פעולות מתוזמנות שצריכות להיות מופעלות
        /// https://docs.google.com/document/d/1qHF57JMXbGIauyQo7vu4xdxTrTOIvqzHdmAsLyHY3TQ/edit#bookmark=id.ytndkiqt9e42
        /// </summary>
        public async Task Run()
        {
            var timer = new PeriodicTimer(TimeSpan.FromSeconds(300));

            while (await timer.WaitForNextTickAsync())
            {
                //רשימת המשימות שהגחע הזמן שלהם להיות מופעלות
                List<App_ScheduledTask> taskToRun = new List<App_ScheduledTask>();


               await _scheduledTask.Items.ForEachAsync(t =>
                {

                    if (t.TaskTime <= DateTime.Now && t.wasDone != true)
                        taskToRun.Add(t);
                });

                if(taskToRun.Count != 0)
                { 
                    foreach(var task in taskToRun)
                    {
                        List<APP_UsersPerSchedueledTask> usersTasks = _userScheduledTask.Items.Where(t => t.ScheduledTaskId == task.IdScheduledTask).ToList();
                        List<APP_UserPerSchool> users = new List<APP_UserPerSchool>();
                        usersTasks.ForEach( u =>
                        {
                            users.Add(_userService.GetUserPerSchoolById(u.UserId).Result);
                        });
                       
                        string? result= await _actionService.executeAction((int)task.ActionId, users);
                        task.LogStatus = result;
                        task.wasDone = true;
                    }
                    await _scheduledTask.SaveChangesAsync();
                }
            }
        }


    }
}

using System.Collections.Generic;
using System.Web.Mvc;
using TimeBookingSystem.DAL;
using TimeBookingSystem.Models;

namespace TimeBookingSystem.Controllers
{
    public class HomeController : Controller
    {
        TBSDAL _tBSDAL = new TBSDAL();
        public ActionResult Index()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            //string dofw = Util.GetFirstDateOfWeek(DateTime.Now, DayOfWeek.Monday).ToString("yyyy-MM-dd");
            //List<TimesheetModel> _TimesheetModelList = _tBSDAL.GetTimeSheet(_UserInfo.DomainID, dofw);
            //ViewBag._TimesheetModelList= _TimesheetModelList;
            return View();
        }

        public ActionResult Profile()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }            
            return View();
        }

        public ActionResult GetAllInternalOrders(string companyCode, string orderType, string orderDescription, string orderNumber)
        {
            return PartialView("_PartialSearchTable", _tBSDAL.GetAllInternalOrders(companyCode, orderType, orderDescription, orderNumber));
        }

        //public JsonResult SubmitTimeSheet(FormCollection form)
        public JsonResult SubmitTimeSheet(string JSONData,string _Date)
        {            
            //string JSONData = form["txtArray"];
            ClsResponse objRes=new ClsResponse();

            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];

            if (_UserInfo == null)
            {
                objRes.IsWarn = true;
                objRes.Msg = "Session Expired..!";
                return new JsonResult { Data = objRes, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
            }

            // List<TimesheetModel> list= JsonConvert.DeserializeObject<List<TimesheetModel>>(JSONData);
            //JSONData = JsonConvert.SerializeObject(list);
            long res = _tBSDAL.SubmitTimesheet(JSONData,_Date,_UserInfo.DomainID);

            if (res > 0)
            {
                objRes.IsSuccess = true;
                objRes.Msg = "Your Timesheet Successfully Submitted.";               
            }
            else
            {
                objRes.IsWarn = true;
                objRes.Msg = "Something went wrong..!";               
            }
            //TempData["ResultMessage"] = objRes;
            // return RedirectToAction("Index");

            return new JsonResult { Data = objRes, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }
   
        //public JsonResult SubmitTimeSheet(FormCollection form)
        public JsonResult SaveTimeSheet(string JSONData,string activeDate)
        {            
            //string JSONData = form["txtArray"];
            ClsResponse objRes=new ClsResponse();
            // List<TimesheetModel> list= JsonConvert.DeserializeObject<List<TimesheetModel>>(JSONData);
            //JSONData = JsonConvert.SerializeObject(list);

            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];

            if (_UserInfo == null)
            {
                objRes.IsWarn = true;
                objRes.Msg = "Session Expired..!";
                return new JsonResult { Data = objRes, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
            }

            long res = _tBSDAL.SaveTimesheet(JSONData, activeDate,_UserInfo.DomainID);

            if (res > 0)
            {
                objRes.IsSuccess = true;
                objRes.Msg = "Your Timesheet Successfully Saved.";               
            }
            else
            {
                objRes.IsWarn = true;
                objRes.Msg = "Something went wrong..!";               
            }
            //TempData["ResultMessage"] = objRes;
            // return RedirectToAction("Index");

            return new JsonResult { Data = objRes, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }
   
        public JsonResult DeleteTimesheetRecord(long Id)
        {  
            ClsResponse clsResponse = _tBSDAL.DeleteTimesheetRecord(Id);            
            return new JsonResult { Data = clsResponse, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }
    
        public ActionResult GetTimeSheet(string _Date)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            if (_UserInfo == null)
            {
                return PartialView("_PartialTableBody", new List<TimesheetModel>());
            }
            List<TimesheetModel> submitList =_tBSDAL.GetTimeSheet(_UserInfo.DomainID, _Date);
            List<TimesheetModel> saveList =_tBSDAL.GetTimeSheetSave(_UserInfo.DomainID, _Date);
            List<TimesheetModel> allList= new List<TimesheetModel>();
            allList.AddRange(submitList);
            allList.AddRange(saveList);
            return PartialView("_PartialTableBody", allList);
        }


        public ActionResult GetTimeSheetCarryForward(string _Date)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            if (_UserInfo == null)
            {
                return PartialView("_PartialTableBody", new List<TimesheetModel>());
            }
            List<TimesheetModel> submitList = _tBSDAL.GetTimeSheetCarryForward(_UserInfo.DomainID, _Date);
            List<TimesheetModel> saveList = _tBSDAL.GetTimeSheetSavecarryforward(_UserInfo.DomainID, _Date);
            List<TimesheetModel> allList = new List<TimesheetModel>();
            allList.AddRange(submitList);
            allList.AddRange(saveList);
            return PartialView("_PartialTableBody", allList);
           // return Json(allList);
        }


        public JsonResult GetTotalHrs(string DateFrom, string DateTo)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            if (_UserInfo == null)
            {
                return new JsonResult { Data = null, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
            }
            //return PartialView("_PartialTableBody", _tBSDAL.GetTotalHrs(_UserInfo.DomainID, DateFrom, DateTo));
            return new JsonResult { Data = _tBSDAL.GetTotalHrs(_UserInfo.DomainID, DateFrom, DateTo), JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

    }
}

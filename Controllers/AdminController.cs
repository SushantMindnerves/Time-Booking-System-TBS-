using System.Web.Mvc;
using TimeBookingSystem.DAL;
using TimeBookingSystem.Models;

namespace TimeBookingSystem.Controllers
{
    public class AdminController : Controller
    {
        TBSDAL _tbsDAL = new TBSDAL();
        // GET: Admin
        public ActionResult Index()
        {
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            ActionResult action = CheckAdminAuth();
            if (action != null)
            {
                return action;
            }

            ViewBag._UserMasterList = _tbsDAL.GetAllAuthorisedUsers();
            return View();
        }

        public ActionResult SearchAndExport()
        {
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }
            ActionResult action = CheckAdminAuth();
            if (action != null)
            {
                return action;
            }

            ViewBag._TimesheetModeListExport = null;
            return View();
        }
      

        public ActionResult SearchAndExportUser()
        {
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            ViewBag._TimesheetModeListExport = null;
            return View();
        }

        public ActionResult SearchAndExportAllUser()
        {
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            ViewBag._TimesheetModeListExportAllUser = null;
            return View();
        }

        public JsonResult ActiveDeActiveUserAndRecords(int id, bool IsActive)
        {
            ClsResponse clsResponse = new ClsResponse();
            bool check = _tbsDAL.ActiveDeActiveUserAndRecords(id, IsActive);
            if (check)
            {
                clsResponse.IsSuccess = true;
                if (IsActive)
                {
                    clsResponse.Msg = "User Activated successfully..!";
                }
                else
                {
                    clsResponse.Msg = "User De-Activated successfully..!";
                }
            }
            else
            {
                clsResponse.IsWarn = true;
                clsResponse.Msg = "Something went wrong..!";
            }
            return new JsonResult { Data = clsResponse, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        public ActionResult GetAllUser()
        {                     
            ViewBag._UserMasterList = _tbsDAL.GetAllAuthorisedUsers();
            return PartialView("_PartialUserData", ViewBag._UserMasterList);
        }

        public ActionResult GetTimesheetDataForExport(string StartDate, string EndDate)
        {
            if (string.IsNullOrEmpty(StartDate))
            {
                StartDate = null;
            }

            if (string.IsNullOrEmpty(EndDate))
            {
                EndDate = null;
            }

            ViewBag._TimesheetModeListExport = _tbsDAL.GetTimeSheetExport(StartDate,EndDate);
            return PartialView("_PartialSearchData", ViewBag._TimesheetModeListExport);
        }

        public ActionResult ExportReport(string StartDate,string EndDate)
        {
            if (string.IsNullOrEmpty(StartDate))
            {
                StartDate = null;
            }
            if (string.IsNullOrEmpty(EndDate))
            {
                EndDate = null;
            }
           
            ViewBag._TimesheetModeListExport = _tbsDAL.GetTimeSheetExport(StartDate, EndDate);
            return PartialView("_PartialExportData", ViewBag._TimesheetModeListExport);
        }

        public ActionResult ExportReportAllUser(string StartDate, string EndDate)
        {
            if (string.IsNullOrEmpty(StartDate))
            {
                StartDate = null;
            }
            if (string.IsNullOrEmpty(EndDate))
            {
                EndDate = null;
            }

            ViewBag._TimesheetModeListExportAllUser = _tbsDAL.GetTimeSheetExportUserAllUser(StartDate, EndDate);
            return PartialView("_PartialExportDataUserAllUser", ViewBag._TimesheetModeListExportAllUser);
        }

        public ActionResult GetTimesheetDataForExportUser(string StartDate, string EndDate)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];

            if (_UserInfo == null)
            {
                ViewBag._TimesheetModeListExport = null;
                return PartialView("_PartialSearchDataUser", ViewBag._TimesheetModeListExport);
            }

            if (string.IsNullOrEmpty(StartDate))
            {
                StartDate = null;
            }
           
            if (string.IsNullOrEmpty(EndDate))
            {
                EndDate = null;
            }

            ViewBag._TimesheetModeListExport = _tbsDAL.GetTimeSheetExportUser(_UserInfo.DomainID, StartDate,EndDate);
            return PartialView("_PartialSearchDataUser", ViewBag._TimesheetModeListExport);
        }

        public ActionResult GetTimesheetDataForExportUserAllUser(string StartDate, string EndDate)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];

            if (_UserInfo == null)
            {
                ViewBag._TimesheetModeListExportAllUser = null;
                return PartialView("_PartialSearchDataUserForAllUser", ViewBag._TimesheetModeListExportAllUser);
            }

            if (string.IsNullOrEmpty(StartDate))
            {
                StartDate = null;
            }

            if (string.IsNullOrEmpty(EndDate))
            {
                EndDate = null;
            }

            ViewBag._TimesheetModeListExportAllUser = _tbsDAL.GetTimeSheetExportUserAllUser( StartDate, EndDate);
            return PartialView("_PartialSearchDataUserForAllUser", ViewBag._TimesheetModeListExportAllUser);
        }


        public ActionResult ExportReportUser(string StartDate,string EndDate)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];

            if (_UserInfo == null)
            {
                ViewBag._TimesheetModeListExport = null;
                return PartialView("_PartialExportDataUser", ViewBag._TimesheetModeListExport);
            }

            if (string.IsNullOrEmpty(StartDate))
            {
                StartDate = null;
            }
            if (string.IsNullOrEmpty(EndDate))
            {
                EndDate = null;
            }
           
            ViewBag._TimesheetModeListExport = _tbsDAL.GetTimeSheetExportUser(_UserInfo.DomainID,StartDate, EndDate);
            return PartialView("_PartialExportDataUser", ViewBag._TimesheetModeListExport);
        }

        public ActionResult ExportReportUserAlluser(string StartDate, string EndDate)
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];

            if (_UserInfo == null)
            {
                ViewBag._TimesheetModeListExportAllUser = null;
                return PartialView("_PartialExportDataUserAllUser", ViewBag._TimesheetModeListExportAllUser);
            }

            if (string.IsNullOrEmpty(StartDate))
            {
                StartDate = null;
            }
            if (string.IsNullOrEmpty(EndDate))
            {
                EndDate = null;
            }

            ViewBag._TimesheetModeListExportAllUser = _tbsDAL.GetTimeSheetExportUserAllUser( StartDate, EndDate);
            return PartialView("_PartialExportDataUserAllUser", ViewBag._TimesheetModeListExportAllUser);
        }

        public ActionResult AddNewAuthorisedUser(string domainId, string empcode, string empName, string segment, string emailId, bool isActive)
        {
            ActionResult action = CheckAdminAuth();
            if (action != null)
            {
                return action;
            }
            bool check = _tbsDAL.AddNewAuthorisedUser(domainId, empcode, empName, segment, emailId, isActive);
            ClsResponse clsResponse = new ClsResponse();
            if (check)
            {
                clsResponse.IsSuccess = true;
                clsResponse.Msg = "User Added successfully..!";

            }
            else
            {
                clsResponse.IsWarn = true;
                clsResponse.Msg = "Something went wrong..!";
            }
            return new JsonResult { Data = clsResponse, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }


        public ActionResult CheckAdminAuth()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            else if (_UserInfo.RoleId <= 0)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                return null;
            }
        }


    }
}
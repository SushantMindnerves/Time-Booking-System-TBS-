using System;
using System.Collections.Generic;
using System.Configuration;
using System.DirectoryServices;
using System.DirectoryServices.ActiveDirectory;
using System.Security.Principal;
using System.Web.Mvc;
using TimeBookingSystem.DAL;
using TimeBookingSystem.Models;

namespace TimeBookingSystem.Controllers
{
    public class LoginController : Controller
    {
        TBSDAL _tbsDAL = new TBSDAL();
        // GET: Login
        public ActionResult Index(bool isDiffUser = false, string DomainId = "")
        {
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            if (string.IsNullOrEmpty(DomainId) && !isDiffUser)
            {
                DomainId = getUser();
                if (!string.IsNullOrEmpty(DomainId))
                    return autoLogin(DomainId);

            }
            else if (!string.IsNullOrEmpty(DomainId))
            {
               return autoLogin(DomainId);
            }

            return View(new UserInfo());
        }

        ActionResult autoLogin(string DomainId)
        {
            UserInfo userInfo = new UserInfo();
            userInfo.DomainID = DomainId;
            userInfo.Password = ConfigurationManager.AppSettings["MasterPwd"].ToString();
            return ValidateUser(userInfo);
        }

        [HttpPost]
        public ActionResult ValidateUser(UserInfo _userInfo)
        {
            ClsResponse clsResponse = new ClsResponse();
            try
            {
                string LDAPPath = ConfigurationManager.AppSettings["LDAP"].ToString();
                DirectorySearcher mySearcher;
                SearchResult resEnt;
                string ADUserAccess = _userInfo.DomainID;
                string SecurityPwd = _userInfo.Password;
                if (ConfigurationManager.AppSettings["MasterPwd"].ToString().Equals(_userInfo.Password))
                {
                    ADUserAccess = ConfigurationManager.AppSettings["LDAPUSer"].ToString();
                    SecurityPwd = ConfigurationManager.AppSettings["LDAPPwd"].ToString();
                }

                DirectoryEntry de = new DirectoryEntry(LDAPPath, ADUserAccess, SecurityPwd, AuthenticationTypes.Secure);

                string strAccountFilter = "samaccountname";
                string strSearch = strAccountFilter + "=" + _userInfo.DomainID;

                DirectorySearcher dsSystem = new DirectorySearcher(de, strSearch);
                SearchResult srResult = dsSystem.FindOne();
                var emailId = "";
                if (srResult != null)
                {
                    if (srResult.Properties.Contains("mail"))
                        _userInfo.EmailId = emailId = srResult.Properties["mail"][0].ToString() ?? "";
                }

                //var emailId = GetProperty(resEnt, "mail");
                List<UserInfo> _userInfoList = _tbsDAL.GetUserAuthorisation(emailId);

                if (_userInfoList.Count != 0)
                {
                    UserInfo _sapUserInfo = TBSDAL.GetEmployeeCodeAndName(emailId);

                    Session["empCode"] = _userInfo.EmpCode = _sapUserInfo.EmpCode;
                    Session["empName"] = _userInfo.Name = _sapUserInfo.Name;
                    Session["userId"] = _userInfo.userId = _userInfoList[0].userId;
                    _userInfo.RoleId = _userInfoList[0].RoleId;

                    Session["__UserInfo"] = _userInfo;

                    if (!string.IsNullOrEmpty(_sapUserInfo.EmpCode))
                    {
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        clsResponse.Msg = "Unable to fetch user details.  Please contact IT Admin.";
                        clsResponse.IsWarn = true;
                    }
                }
                else
                {
                    clsResponse.Msg = "Not an authorised user.  Please contact IT Admin.";
                    clsResponse.IsWarn = true;
                }
            }
            catch (Exception ex)
            {
                clsResponse.Msg = "Wrong Username or Password.- " + ex.Message.ToString();
                clsResponse.IsWarn = true;
            }
            TempData["ResultMessage"] = clsResponse;
            return RedirectToAction("Index", "Login", new { isDiffUser = true });
        }

        public ActionResult LogOut()
        {
            Session["empCode"] = null;
            Session["empName"] = null;
            Session["userId"] = null;
            Session["__UserInfo"] = null;
            return RedirectToAction("Index", "Login", new { isDiffUser = true });
        }

        string getUser()
        {
            string DomainID = string.Empty;
            //string userName = WindowsIdentity.GetCurrent().Name;
            var user = HttpContext.User.Identity as WindowsIdentity;
            if (user != null && user.Name != "")
            {
                var arr = user.Name.Split('\\');
                if (arr.Length > 0)
                {
                    DomainID = arr[1];
                }
                else
                {
                    DomainID = arr[0];
                }
            }
            return DomainID;
        }


    }
}
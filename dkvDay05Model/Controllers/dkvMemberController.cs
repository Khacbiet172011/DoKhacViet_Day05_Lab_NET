using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using dkvDay05Model.Models;

namespace dkvDay05Model.Controllers
{
    
        public class dkvMemberController : Controller
        {
            static List<dkvMember> members = new List<dkvMember>()
        {
            new dkvMember { dkvMemberId = Guid.NewGuid().ToString(), dkvMemberUserName = "dkvhung", dkvMemberFullNameName = "Trịnh Văn Chung", dkvMemberPassword = "A123@12", dkvMemberEmail = "chungtrinhj@gmail.com" },
            new dkvMember { dkvMemberId = Guid.NewGuid().ToString(), dkvMemberUserName = "tvanh",   dkvMemberFullNameName = "Trần Văn Anh",   dkvMemberPassword = "B123@34", dkvMemberEmail = "anhtran@gmail.com" },
            new dkvMember { dkvMemberId = Guid.NewGuid().ToString(), dkvMemberUserName = "nthao",   dkvMemberFullNameName = "Nguyễn Thị Thảo", dkvMemberPassword = "C123@56", dkvMemberEmail = "thaonguyen@gmail.com" },
            new dkvMember { dkvMemberId = Guid.NewGuid().ToString(), dkvMemberUserName = "pvnam",   dkvMemberFullNameName = "Phạm Văn Nam",   dkvMemberPassword = "D123@78", dkvMemberEmail = "nampham@gmail.com" },
            new dkvMember { dkvMemberId = Guid.NewGuid().ToString(), dkvMemberUserName = "ltmai",   dkvMemberFullNameName = "Lê Thị Mai",     dkvMemberPassword = "E123@90", dkvMemberEmail = "maile@gmail.com" }
        };
            public IActionResult Index()
            {
                // scaffolding

                return View(members);
            }
            // Get dkvCreate
            public IActionResult dkvCreate()
            {
                return View();
            }

            // POST dkvCreate
            [HttpPost]
            public IActionResult dkvCreate(dkvMember model)
            {
                var member = new dkvMember();
                member.dkvMemberId = Guid.NewGuid().ToString();
                member.dkvMemberFullNameName = model.dkvMemberFullNameName;
                member.dkvMemberUserName = model.dkvMemberUserName;
                member.dkvMemberPassword = model.dkvMemberPassword;
                member.dkvMemberEmail = model.dkvMemberEmail;

                members.Add(member);

                return RedirectToAction("Index");
            }

            // Get dkvEdit
            [HttpGet]
            public IActionResult dkvEdit(string id)
            {
                var model = members.Where(x => x.dkvMemberId == id).FirstOrDefault();
                return View(model);
            }
            [HttpPost]
            public IActionResult dkvEdit(string id, dkvMember model)
            {
                members.Where(x => x.dkvMemberId == id).FirstOrDefault().dkvMemberFullNameName = model.dkvMemberFullNameName;
                members.Where(x => x.dkvMemberId == id).FirstOrDefault().dkvMemberUserName = model.dkvMemberUserName;
                members.Where(x => x.dkvMemberId == id).FirstOrDefault().dkvMemberPassword = model.dkvMemberPassword;
                members.Where(x => x.dkvMemberId == id).FirstOrDefault().dkvMemberEmail = model.dkvMemberEmail;

                return RedirectToAction("Index");
            }

            // Details
            [HttpGet]
            public IActionResult dkvDetails(string id)
            {
                var model = members.Where(x => x.dkvMemberId == id).FirstOrDefault();
                return View(model);
            }

            // dkvDelete
            [HttpGet]
            public IActionResult dkvDelete(string id)
            {
                var model = members.Where(x => x.dkvMemberId == id).FirstOrDefault();
                return View(model);
            }
            [HttpPost]
            public IActionResult dkvDelete(string id, dkvMember model)
            {
                // Tìm thành viên theo dkvMemberId
                var member = members.FirstOrDefault(m => m.dkvMemberId == id);
                if (member != null)
                {
                    members.Remove(member); // Xóa khỏi danh sách
                }
                return RedirectToAction("Index");
            }
            public IActionResult dkvGetMember()
            {
                var dkvMember = new dkvMember();
                dkvMember.dkvMemberId = Guid.NewGuid().ToString();
                dkvMember.dkvMemberUserName = "dkv";
                dkvMember.dkvMemberFullNameName = "khac viet ";
                dkvMember.dkvMemberPassword = "A123@12";
                dkvMember.dkvMemberEmail = "dov28501@gmail.com";

                ViewBag.dkvMember = dkvMember;

                return View();
            }
        public IActionResult dkvListMembers()
        {
            return View(members);
        }
    }
    }


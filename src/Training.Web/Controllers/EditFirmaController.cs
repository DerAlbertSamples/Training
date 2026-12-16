using System;
using System.Data.Entity;
using System.Web.Mvc;
using System.Linq;
using Training.Web.Entities;
using Training.Web.Infrastructure.Mappings;
using Training.Web.Models;

namespace Training.Web.Controllers
{
    public class EditFirmaController : BaseController
    {
        public ActionResult Index()
        {
            return View(DbContext.Firmen.ToArray().Select(f => FirmaMapper.ToIndexModel(f)).ToArray());
        }

        [Authorize]
        public ActionResult Create()
        {
            return View(new EditFirmaCreateModel());
        }

        [HttpPost]
        [Authorize]
        public ActionResult Create(EditFirmaCreateModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var firma = FirmaMapper.ToFirma(model);
            DbContext.Firmen.Add(firma);
            DbContext.SaveChanges();
            return RedirectToAction("Details", new {firma.Id});
        }

        Firma FindFirma(int id)
        {
            return DbContext.Firmen.SingleOrDefault(f => f.Id == id);
        }

        EditFirmaDetailsModel FindFirmaComplete(int id)
        {
            var firma =
                DbContext.Firmen.Include(f => f.Abteilungen.Select(a => a.Personen))
                         .SingleOrDefault(f => f.Id == id);
            return firma == null ? null : FirmaMapper.ToDetailsModel(firma);
        }

        [Authorize]
        public ActionResult Edit(int id)
        {
            var firma = FindFirma(id);
            if (firma == null)
                return new HttpNotFoundResult();

            return View(FirmaMapper.ToEditModel(firma));
        }

        [HttpPost]
        [Authorize]
        public ActionResult Edit(int id, EditFirmaEditModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var firma = FindFirma(id);
            if (firma == null)
                return new HttpNotFoundResult();
            FirmaMapper.Apply(model, firma);

            DbContext.SaveChanges();
            return RedirectToAction("Details", new {id});
        }

        public ActionResult Details(int id)
        {
            var firma = FindFirmaComplete(id);

            if (firma == null)
                return new HttpNotFoundResult();

            return View(firma);
        }

        [Authorize]
        public ActionResult Delete(int id)
        {
            var firma = FindFirma(id);
            if (firma == null)
                return new HttpNotFoundResult();

            return View(FirmaMapper.ToDeleteModel(firma));
        }

        [HttpPost]
        [ActionName("Delete")]
        [Authorize]
        public ActionResult DeletePost(int id)
        {
            var firma = FindFirma(id);
            if (firma == null)
                return new HttpNotFoundResult();

            DbContext.Firmen.Remove(firma);
            DbContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
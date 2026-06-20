using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using sensor.Models;

namespace sensor.Controllers
{
    public class sensorController : Controller
    {
        private LP2Entities db = new LP2Entities();

        // GET: sensor
        public ActionResult Index()
        {
            return View(db.sensores.ToList());
        }

        // GET: sensor/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            sensores sensores = db.sensores.Find(id);
            if (sensores == null)
            {
                return HttpNotFound();
            }
            return View(sensores);
        }

        // GET: sensor/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: sensor/Create
        // Para proteger-se contra ataques de excesso de postagem, ative as propriedades específicas às quais deseja se associar. 
        // Para obter mais detalhes, confira https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "id_sensor,tipo_sensor,comodo,status_sensor")] sensores sensores)
        {
            if (ModelState.IsValid)
            {
                db.sensores.Add(sensores);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(sensores);
        }

        // GET: sensor/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            sensores sensores = db.sensores.Find(id);
            if (sensores == null)
            {
                return HttpNotFound();
            }
            return View(sensores);
        }

        // POST: sensor/Edit/5
        // Para proteger-se contra ataques de excesso de postagem, ative as propriedades específicas às quais deseja se associar. 
        // Para obter mais detalhes, confira https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "id_sensor,tipo_sensor,comodo,status_sensor")] sensores sensores)
        {
            if (ModelState.IsValid)
            {
                db.Entry(sensores).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(sensores);
        }

        // GET: sensor/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            sensores sensores = db.sensores.Find(id);
            if (sensores == null)
            {
                return HttpNotFound();
            }
            return View(sensores);
        }

        // POST: sensor/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            sensores sensores = db.sensores.Find(id);
            db.sensores.Remove(sensores);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

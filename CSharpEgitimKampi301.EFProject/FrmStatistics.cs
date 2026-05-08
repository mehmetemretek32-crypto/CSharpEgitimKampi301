using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpEgitimKampi301.EFProject
{
    public partial class FrmStatistics : Form
    {
        public FrmStatistics()
        {
            InitializeComponent();
        }

       EgitimKampiEFTravelDbEntities db = new EgitimKampiEFTravelDbEntities();
        

        private void label1_Click(object sender, EventArgs e)
        {
            

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmStatistics_Load(object sender, EventArgs e)
        {
            
            lblLocationCount.Text = db.Location.Count().ToString();
            lblCapacity.Text = db.Location.Sum(x => x.Capacity).ToString();
            lblGuideCount.Text= db.Guide.Count().ToString();
            lblAvgCapacity.Text = db.Location.Average(x => x.Capacity ?? 0).ToString("0.0");
            lblAvgLocationPrice.Text = db.Location.Average(x => x.Price ?? 0).ToString("0.0");

            int lastCountryId = db.Location.Max(x => x.LocationId);
            lblLastAddCountry.Text = db.Location.Where(x => x.LocationId == lastCountryId).Select(y => y.Country).FirstOrDefault();

            lblNevsehirCapacity.Text = db.Location.Where(x => x.City == "Nevşehir").Select(y => y.Capacity).FirstOrDefault().ToString();
            lblAvgTürkiyeCapacity.Text = db.Location.Where(x => x.Country == "Türkiye").Average(y => y.Capacity ?? 0).ToString("0.0");
            var ıstabulGuideName= db.Location.Where(x => x.City == "İstanbul").Select(y =>y.GuideId).FirstOrDefault();
            lblIStanbulGuide.Text=db.Guide.Where(x => x.GuideId == ıstabulGuideName).Select(y => y.GuideName + " " + y.GuideSurname).FirstOrDefault().ToString();
            var maxCapacityTour = db.Location.Max(x => x.Capacity);
            lblMaxCapacity.Text= db.Location.Where(x=>x.Capacity == maxCapacityTour).Select(y => y.City).FirstOrDefault().ToString();
            var mostExpensiveTour = db.Location.Max(x => x.Price);
            lblMostPriceTour.Text= db.Location.Where(x => x.Price == mostExpensiveTour).Select(y => y.City).FirstOrDefault().ToString();
            var guideIdByNameMelikeErtas= db.Guide.Where(x => x.GuideName == "Melike" && x.GuideSurname == "Ertaş").Select(y => y.GuideId).FirstOrDefault();
            lblmelikeTourCount.Text = db.Location.Where(x => x.GuideId == guideIdByNameMelikeErtas).Count().ToString();


        }

        private void lblGuideCount_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void lblLastAddCountry_Click(object sender, EventArgs e)
        {

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace vebprodavnica
{
    public partial class index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                List<Artikl> vebprodavnica = (List<Artikl>)Application["VebProdavnica"];
                DropDownList1.Items.Clear(); //prozivodjac
                DropDownList1.Items.Add("");
                DropDownList2.Items.Clear(); //kamera
                DropDownList2.Items.Add("");
                DropDownList3.Items.Clear(); //ekran
                DropDownList3.Items.Add("");
                DropDownList5.Items.Clear(); //procesor
                DropDownList5.Items.Add("");
                foreach (Artikl x in vebprodavnica)
                {
                    if (DropDownList1.Items.FindByValue(x.Proizvodjac) == null)
                        DropDownList1.Items.Add(x.Proizvodjac);
                    if (DropDownList2.Items.FindByValue(x.Kamera) == null)
                        DropDownList2.Items.Add(x.Kamera);
                    if (DropDownList3.Items.FindByValue(x.Ekran) == null)
                        DropDownList3.Items.Add(x.Ekran);
                    if (DropDownList5.Items.FindByValue(x.Procesor) == null)
                        DropDownList5.Items.Add(x.Procesor);
                }

            }
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            List<Artikl> vebprodavnica = (List<Artikl>)Application["VebProdavnica"];
            List<Artikl> filtriranalista = new List<Artikl>();
            if (string.IsNullOrEmpty(DropDownList1.SelectedValue) &&
            string.IsNullOrEmpty(DropDownList2.SelectedValue) &&
            string.IsNullOrEmpty(DropDownList3.SelectedValue) &&
            string.IsNullOrEmpty(DropDownList4.SelectedValue) &&
            string.IsNullOrEmpty(DropDownList5.SelectedValue)
            )
                Response.Write("<script>alert('Izaberite bar jedan podatak!')</script>");
            else
            {
                foreach (Artikl x in vebprodavnica)
                {
                    if (
                   //proizvodjac
                   (string.IsNullOrEmpty(DropDownList1.SelectedValue) ||
                    DropDownList1.SelectedValue == x.Proizvodjac) &&

                   //kamera
                   (string.IsNullOrEmpty(DropDownList2.SelectedValue) ||
                   DropDownList2.SelectedValue == x.Kamera) &&
                   //ekran
                   (string.IsNullOrEmpty(DropDownList3.SelectedValue) ||
                   DropDownList3.SelectedValue == x.Ekran) &&
                   //procesor
                   (string.IsNullOrEmpty(DropDownList5.SelectedValue) ||
                    DropDownList5.SelectedValue == x.Procesor) &&
                   //ram
                   (string.IsNullOrEmpty(DropDownList4.SelectedValue) ||
                   DropDownList4.SelectedValue == x.Ram)
                   )
                        filtriranalista.Add(x);
                }
                GridView1.DataSource = filtriranalista;
                GridView1.DataBind();
            }
        }
    }
}
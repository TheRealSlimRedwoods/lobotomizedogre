using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI.WebControls;

public partial class _Default : System.Web.UI.Page
{


    SqlConnection kon = new SqlConnection(ConfigurationManager.ConnectionStrings["AdventureWorks2014"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            RBLFunction.SelectedIndex = 0;
            txtNazivTabele.Enabled = true;
            chkPodrazumevani.Enabled = false;
            DDKolona.Enabled = false;

            txtNazivKolone.Enabled = true;
            chkKolona.Enabled = false;
            DDTip.Enabled = false;

            buttonInsert.Enabled = buttonCreate.Enabled = true;


            
            txtPodatak.Enabled = buttonInsert.Enabled = buttonAddVariant.Enabled = false;

            txtVrednost.Enabled = chkVrednost.Enabled = DDVrednost.Enabled = buttonRemoveVariant.Enabled = false;

            buttonShow.Enabled = GridView1.Enabled = false;
        }
    }
    protected void RBLFunction_SelectedIndexChanged(object sender, EventArgs e)
    {
        switch (RBLFunction.SelectedIndex)
        {
            case 0:
                {
                    txtNazivTabele.Enabled = true;
                    chkPodrazumevani.Enabled = false;
                    DDKolona.Enabled = false;

                    txtNazivKolone.Enabled = true;
                    chkKolona.Enabled = true;
                    DDTip.Enabled = false;

                    buttonInsert.Enabled = buttonCreate.Enabled = true;

                    txtPodatak.Enabled = buttonInsert.Enabled = buttonAddVariant.Enabled = false;

                    txtVrednost.Enabled = chkVrednost.Enabled = DDVrednost.Enabled = buttonRemoveVariant.Enabled = false;

                    buttonShow.Enabled = GridView1.Enabled = false;
                }
                break;
            case 1:
                {
                    txtNazivTabele.Enabled = true;
                    chkPodrazumevani.Enabled = false;
                    DDKolona.Enabled = false;

                    txtNazivKolone.Enabled = true;
                    chkKolona.Enabled = true;
                    DDTip.Enabled = false;

                    buttonInsert.Enabled =  true;
                    buttonCreate.Enabled = false;

                    txtPodatak.Enabled = buttonInsert.Enabled = buttonAddVariant.Enabled = false;

                    txtVrednost.Enabled = chkVrednost.Enabled = DDVrednost.Enabled = buttonRemoveVariant.Enabled = false;

                    buttonShow.Enabled = GridView1.Enabled = true;
                }
                break;
            case 2:
                {
                    txtNazivTabele.Enabled = true;
                    chkPodrazumevani.Enabled = true;
                    DDKolona.Enabled = false;

                    txtNazivKolone.Enabled = true;
                    chkKolona.Enabled = true;
                    DDTip.Enabled = true;

                    buttonInsert.Enabled = false;
                    buttonCreate.Enabled = false;

                    txtPodatak.Enabled = buttonInsert.Enabled = buttonAddVariant.Enabled = true;

                    txtVrednost.Enabled = chkVrednost.Enabled = DDVrednost.Enabled = buttonRemoveVariant.Enabled = false;

                    buttonShow.Enabled = GridView1.Enabled = true;
                }
                break;
            case 3:
                {
                    txtNazivTabele.Enabled = false;
                    chkPodrazumevani.Enabled = false;
                    DDKolona.Enabled = false;

                    txtNazivKolone.Enabled = false;
                    chkKolona.Enabled = false;
                    DDTip.Enabled = false;

                    buttonInsert.Enabled = false;
                    buttonCreate.Enabled = false;

                    txtPodatak.Enabled = buttonInsert.Enabled = buttonAddVariant.Enabled = false;

                    txtVrednost.Enabled = chkVrednost.Enabled = DDVrednost.Enabled = buttonRemoveVariant.Enabled = true;

                    buttonShow.Enabled = true; 
                    GridView1.Enabled = true;
                }
                break;
        }
    }

    
    protected void chkPodrazumevati_CheckedChanged(object sender, EventArgs e)
    {
        if (chkPodrazumevani.Checked)
        {

            txtNazivTabele.Enabled = false;
            if (RBLFunction.SelectedIndex == 1)
            {
                txtNazivTabele.Text = "Person.Password";
            }
            else
            {
                txtNazivTabele.Text = "Domaci";
            }
        }
        else
        {
            txtNazivTabele.Enabled = true;
        }

    }

    protected void chkKolona_CheckedChanged(object sender, EventArgs e)
    {
        if (chkKolona.Checked)
        {
            
            SqlDataAdapter k = new SqlDataAdapter("select * from " + txtNazivTabele.Text, kon);
            DataSet d = new DataSet();
            k.Fill(d);
            DDKolona.DataSource = d.Tables[0].Columns;
            DDKolona.DataBind();
            DDKolona.Enabled = true;

            txtNazivKolone.Enabled = false;
            txtNazivKolone.Text = DDKolona.SelectedValue;
        }
        else
        {
            txtNazivKolone.Enabled = true;
            DDKolona.Enabled = false;
        }
    }

    protected void chkTip_CheckedChanged(object sender, EventArgs e)
    {
        if (chkTip.Checked)
        {
            DDTip.Enabled = true;

            txtTipKolone.Enabled = false;
            txtTipKolone.Text = DDTip.SelectedValue;
        }
        else
        {
            txtTipKolone.Enabled = true;
            DDTip.Enabled = false;
        }
    }

    protected void DDKolona_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtNazivKolone.Text = DDKolona.SelectedValue;
    }

    protected void DDTip_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipKolone.Text = DDTip.SelectedValue;
    }

    protected void chkVrednosti_CheckedChanged(object sender, EventArgs e)
    {
        if (chkVrednost.Checked)
        {
           
            SqlDataAdapter k = new SqlDataAdapter("select * from " + txtNazivTabele.Text, kon);
            DataSet d = new DataSet();
            k.Fill(d);
            DDVrednost.Items.Clear();
            for (int i = 0; i < d.Tables[0].Rows.Count; i++)
            {
                DDVrednost.Items.Add(d.Tables[0].Rows[i][0].ToString());
            }

            DDVrednost.Enabled = true;

            txtVrednost.Enabled = false;
            txtVrednost.Text = DDVrednost.SelectedValue;
        }
        else
        {
            txtVrednost.Enabled = true;
            DDVrednost.Enabled = false;
        }
    }

    protected void DDVrednost_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtVrednost.Text = DDVrednost.SelectedValue;
    }
    static string kolona;
    protected void ButtonAdd_Click(object sender, EventArgs e)
    {
        if (RBLFunction.SelectedIndex == 0)
        {
            if (kolona == null)
            {
                kolona += txtNazivKolone.Text + " " + txtTipKolone.Text;
            }
            else
            {
                kolona += ", " + txtNazivKolone.Text + " " + txtTipKolone.Text;
            }
            Label1.Text = "Dodata kolona " + txtNazivKolone.Text;

        }
        if (RBLFunction.SelectedIndex == 1)
        {
          
            SqlCommand com = new SqlCommand("alter table " + txtNazivTabele.Text + " add " + txtNazivKolone.Text + " " + txtTipKolone.Text, kon);
            kon.Open();
            com.ExecuteNonQuery();
            kon.Close();
            kolona = null;
            Label1.Text = "Dodata kolona " + txtNazivKolone.Text + " u tabelu" + txtNazivTabele.Text;
        }
    }

    protected void buttonCreate_Click(object sender, EventArgs e)
    {
        SqlCommand com = new SqlCommand("create table " + txtNazivTabele.Text + " (" + kolona + ")", kon);
        kon.Open();
        com.ExecuteNonQuery();
        kon.Close();
        kolona = null;
        Label1.Text = "Kreirana tabela " + txtNazivTabele.Text;
    }
    static string nazivikolona;
    static string vrednostikolona;
    static int index = 0;
    static string prvaKolona;
    protected void ButtonInsert_Click(object sender, EventArgs e)
    {

        SqlDataAdapter k = new SqlDataAdapter("select top 1 * from " + txtNazivTabele.Text, kon);
        DataSet d = new DataSet();
        k.Fill(d);

        nazivPrveKolone = d.Tables[0].Columns[0].ColumnName;

        string tipKolone = d.Tables[0].Columns[txtNazivKolone.Text].DataType.ToString();
        string formatiranaVrednost;

        if (tipKolone == "System.String" || tipKolone == "System.DateTime")
        {
            formatiranaVrednost = "'" + txtPodatak.Text + "'";
        }
        else
        {
            formatiranaVrednost = txtPodatak.Text.Replace(",", ".");
        }

        if (nazivikolona == null)
        {
            nazivikolona = txtNazivKolone.Text;
            prvaKolona = formatiranaVrednost;
            vrednostikolona = formatiranaVrednost;
        }
        else
        {
            nazivikolona += ", " + txtNazivKolone.Text;
            vrednostikolona += ", " + formatiranaVrednost;
        }

        Label1.Text = "Unet podatak u kolonu " + txtNazivKolone.Text;
    }

    static string dodataKolona;
    static string nazivPrveKolone;

    protected void buttonAddVariant_Click(object sender, EventArgs e)
    {
        string upitInsert = "insert into " + txtNazivTabele.Text + " (" + nazivikolona + ") values (" + vrednostikolona + ")";

 
        SqlCommand com = new SqlCommand(upitInsert, kon);
        kon.Open();
        com.ExecuteNonQuery();

        if (!string.IsNullOrEmpty(dodataKolona) && !string.IsNullOrEmpty(nazivPrveKolone) && !string.IsNullOrEmpty(prvaKolona))
        {
            com.CommandText = "update " + txtNazivTabele.Text + " set " + dodataKolona + " = 'Upisana vrsta' where " + nazivPrveKolone + " = " + prvaKolona;
            com.ExecuteNonQuery();
        }

        kon.Close();
        Label1.Text = "Dodata vrsta u tabelu " + txtNazivTabele.Text + " | " + upitInsert;

        index = 0;
        nazivikolona = null;
        vrednostikolona = null;
        prvaKolona = null;
    }

    protected void ButtonRemoveVariant_Click(object sender, EventArgs e)
    {
       
        SqlDataAdapter k = new SqlDataAdapter("select top 1 * from " + txtNazivTabele.Text, kon);
        DataSet d = new DataSet();
        k.Fill(d);

        string kol1 = d.Tables[0].Columns[0].ColumnName;
        string tipKol1 = d.Tables[0].Columns[0].DataType.ToString();
        string vrednost = (tipKol1 == "System.String" || tipKol1 == "System.DateTime")
            ? "'" + txtVrednost.Text + "'"
            : txtVrednost.Text.Replace(",", ".");

        SqlCommand com = new SqlCommand();
        com.Connection = kon;
        kon.Open();

        if (!string.IsNullOrEmpty(dodataKolona))
        {
            com.CommandText = "update " + txtNazivTabele.Text + " set " + dodataKolona + " = 'Obrisana vrsta' where " + kol1 + " = " + vrednost;
            com.ExecuteNonQuery();
        }

        com.CommandText = "delete from " + txtNazivTabele.Text + " where " + kol1 + " = " + vrednost;
        com.ExecuteNonQuery();

        kon.Close();
    }

    protected void ButtonShow_Click(object sender, EventArgs e)
    {
       
        SqlDataAdapter k = new SqlDataAdapter("select * from " + txtNazivTabele.Text, kon);
        DataSet d = new DataSet();
        k.Fill(d);

        GridView1.DataSource = d.Tables[0];
        GridView1.DataBind();
    }


}

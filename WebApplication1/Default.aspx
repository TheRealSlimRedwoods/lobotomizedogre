<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Rad sa tabelama</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Rad sa tabelama</h1>
            <br />
            Izaberite funkciju:
            <br />
            <br />
            <asp:RadioButtonList ID="RBLFunction" runat="server" AutoPostBack="True"
                RepeatDirection="Horizontal" RepeatLayout="Flow" OnSelectedIndexChanged="RBLFunction_SelectedIndexChanged">
                <asp:ListItem Value="0">Kreiranje tabele</asp:ListItem>
                <asp:ListItem Value="1">Dodavanje kolone</asp:ListItem>
                <asp:ListItem Value="2">Popunjavanje vrsta</asp:ListItem>
                <asp:ListItem Value="3">Brisanje vrsta</asp:ListItem>
            </asp:RadioButtonList>
            <br />
            <br />
            <br />

            Naziv tabele:
            <asp:TextBox ID="txtNazivTabele" runat="server" Width="120px"></asp:TextBox>
            &nbsp;&nbsp;
            <asp:CheckBox ID="chkPodrazumevani" runat="server" AutoPostBack="True" Text="Podrazumevani naziv" OnCheckedChanged="chkPodrazumevati_CheckedChanged" />
            <br />
            <br />

            Naziv kolone:
            <asp:TextBox ID="txtNazivKolone" runat="server" Width="120px"></asp:TextBox>
            &nbsp;&nbsp;
            <asp:CheckBox ID="chkKolona" runat="server" AutoPostBack="True" Text="Izaberi kolonu iz liste" OnCheckedChanged="chkKolona_CheckedChanged" />
            &nbsp;
            <asp:DropDownList ID="DDKolona" runat="server" AutoPostBack="True" Width="100px" OnSelectedIndexChanged="DDKolona_SelectedIndexChanged">
            </asp:DropDownList>
            <br />
            <br />

            Tip kolone:
            <asp:TextBox ID="txtTipKolone" runat="server" Width="120px"></asp:TextBox>
            &nbsp;&nbsp;
            <asp:CheckBox ID="chkTip" runat="server" AutoPostBack="True" Text="Izaberi tip iz liste" OnCheckedChanged="chkTip_CheckedChanged" />
            &nbsp;
            <asp:DropDownList ID="DDTip" runat="server" AutoPostBack="True" Width="100px" OnSelectedIndexChanged="DDTip_SelectedIndexChanged">
                <asp:ListItem>int</asp:ListItem>
                <asp:ListItem>float</asp:ListItem>
                <asp:ListItem>nvarchar(50)</asp:ListItem>
                <asp:ListItem>varchar(50)</asp:ListItem>
                <asp:ListItem>varchar(128)</asp:ListItem>
                <asp:ListItem>datetime</asp:ListItem>
            </asp:DropDownList>
            <br />
            <br />

            <asp:Button ID="buttonAdd" runat="server" Text="Dodaj kolonu" OnClick="ButtonAdd_Click" />
            &nbsp;&nbsp;
            <asp:Button ID="buttonCreate" runat="server" Text="Kreiraj tabelu" OnClick="buttonCreate_Click" />
            <br />
            <br />

            Podatak:
            <asp:TextBox ID="txtPodatak" runat="server" Width="120px"></asp:TextBox>
            &nbsp;&nbsp;
            <asp:Button ID="buttonInsert" runat="server" Text="Unesi podatak" OnClick="ButtonInsert_Click" />
            <br />
            <br />

            <asp:Button ID="buttonAddVariant" runat="server" Text="Dodaj vrstu" OnClick="buttonAddVariant_Click" />
            <br />
            <br />

            Vrednost prve kolone u vrsti za brisanje:
            <asp:TextBox ID="txtVrednost" runat="server" Width="120px"></asp:TextBox>
            &nbsp;&nbsp;
            <asp:CheckBox ID="chkVrednost" runat="server" AutoPostBack="True" Text="Izaberi vrednost iz liste" OnCheckedChanged="chkVrednosti_CheckedChanged" />
            &nbsp;
            <asp:DropDownList ID="DDVrednost" runat="server" AutoPostBack="True" Width="100px" OnSelectedIndexChanged="DDVrednost_SelectedIndexChanged">
            </asp:DropDownList>
            <br />
            <br />

            <asp:Button ID="buttonRemoveVariant" runat="server" Text="Obrisi vrstu" OnClick="ButtonRemoveVariant_Click" />
            <br />
            <br />

            <asp:Label ID="Label1" runat="server"></asp:Label>
            <br />
            <br />

            <asp:Button ID="buttonShow" runat="server" Text="Prikazi sadrzaj tabele" OnClick="ButtonShow_Click" />
            &nbsp;&nbsp;
            <asp:Label ID="Label2" runat="server"></asp:Label>
            <br />
            <br />

            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="True"
                AllowPaging="True" PageSize="20"
                EmptyDataText="Tabela nema nijednu vrstu.">
            </asp:GridView>
        </div>
    </form>
</body>
</html>

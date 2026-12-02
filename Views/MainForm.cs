using MiniTienda.Components;
using MiniTienda.Controllers;
using MiniTienda.Enums;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniTienda.Views;

public partial class MainForm : Form
{
    readonly SessionState session = SessionState.Instance;
    readonly CompanyManager companyManager = CompanyManager.Instance;
    private HomeUC? home;
    private ProductosUC? products;
    private VenderUC? sell;
    private ClientesUC? clients;
    private ClientesAdminUC? adminClients;
    private ProductosAdminUC? adminProducts;
    private UsuariosAdminUc? adminUsers;
    private FacturaAdminUC? adminBill;
    private ConfiguracionUC? configuracionUC;

    private Size originalSize;
    private Point originalLocation;
    private bool isLoggingOut = false;

    public MainForm()
    {
        InitializeComponent();
        originalSize = Size;
        originalLocation = Location;

        home = new HomeUC();
        addUserControl(home);
        UpdateCompanyHeader();

        companyManager.OnCompanyChanged += UpdateCompanyHeader;

        if (session.CurrentUser == null || session.CurrentUser.Role == UserRole.user)
        {
            btn_Admin.Visible = false;
        }
    }

    private void UpdateCompanyHeader()
    {
        if (IsDisposed || Disposing) return;
        lbl_Logo2.Text = companyManager.GetCompany().Name;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        companyManager.OnCompanyChanged -= UpdateCompanyHeader;
        MenuTransition.Stop();
        SlideMenu.Stop();

        home?.Dispose();
        products?.Dispose();
        sell?.Dispose();
        clients?.Dispose();
        adminClients?.Dispose();
        adminProducts?.Dispose();
        adminUsers?.Dispose();
        adminBill?.Dispose();
        configuracionUC?.Dispose();

        base.OnFormClosed(e);

        if (!isLoggingOut)
        {
            Application.Exit();
        }
    }

    private bool dragging = false;
    private Point dragCursorPoint;
    private Point dragFormPoint;

    private void panelTitleBar_MouseDown(object? sender, MouseEventArgs e)
    {
        if (WindowState == FormWindowState.Maximized)
            return;

        dragging = true;
        dragCursorPoint = Cursor.Position;
        dragFormPoint = Location;
    }

    private void panelTitleBar_MouseMove(object? sender, MouseEventArgs e)
    {
        if (dragging && WindowState != FormWindowState.Maximized)
        {
            Point diff = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
            Location = Point.Add(dragFormPoint, new Size(diff));
        }
    }

    private void panelTitleBar_MouseUp(object? sender, MouseEventArgs e)
    {
        dragging = false;
    }

    private void HomeForm_Load(object? sender, EventArgs e)
    {
        originalSize = Size;
        originalLocation = Location;
    }

    private void addUserControl(UserControl userControl)
    {
        userControl.Dock = DockStyle.Fill;
        pnl_Content.Controls.Clear();
        pnl_Content.Controls.Add(userControl);
        userControl.BringToFront();
    }

    bool menuExpand = true;
    private void MenuTransition_Tick(object? sender, EventArgs e)
    {
        if (menuExpand)
        {
            pnl_Menu.Width -= 10;
            if (pnl_Menu.Width <= 57)
            {
                pnl_Menu.Width = 57;
                menuExpand = false;
                MenuTransition.Stop();
            }
        }
        else
        {
            pnl_Menu.Width += 10;
            if (pnl_Menu.Width >= 219)
            {
                pnl_Menu.Width = 219;
                menuExpand = true;
                MenuTransition.Stop();
            }
        }
    }

    private void btn_Menu_Click(object? sender, EventArgs e)
    {
        MenuTransition.Start();
    }

    private void btn_LogOut_Click(object? sender, EventArgs e)
    {
        DialogResult result = MessageBox.Show(
            "¿Estás seguro de que deseas volver al inicio de sesión?",
            "Confirmación de cierre",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            isLoggingOut = true;
            session.Logout();
            Close();
        }
    }

    private void btn_Productos_Click(object? sender, EventArgs e)
    {
        products ??= new ProductosUC();
        addUserControl(products);
    }

    private void btn_Inicio_Click(object? sender, EventArgs e)
    {
        home ??= new HomeUC();
        addUserControl(home);
    }

    private void btn_Vender_Click(object? sender, EventArgs e)
    {
        sell ??= new VenderUC();
        addUserControl(sell);
    }

    private void btn_Clientes_Click(object? sender, EventArgs e)
    {
        clients ??= new ClientesUC();
        addUserControl(clients);
    }

    private void btn_Close_Click(object? sender, EventArgs e)
    {
        DialogResult result = MessageBox.Show(
            "¿Estás seguro de que deseas salir?",
            "Confirmación de cierre",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            Application.Exit();
        }
    }

    private void btn_Maximize_Click(object? sender, EventArgs e)
    {
        if (WindowState == FormWindowState.Maximized)
        {
            WindowState = FormWindowState.Normal;
            Size = originalSize;
            Location = originalLocation;
        }
        else
        {
            originalSize = Size;
            originalLocation = Location;
            MaximizedBounds = Screen.FromControl(this).WorkingArea;
            WindowState = FormWindowState.Maximized;
        }
    }

    private void btn_Minimize_Click(object? sender, EventArgs e)
    {
        WindowState = FormWindowState.Minimized;
    }

    bool slideMenu = false;
    private void SlideMenu_Tick(object? sender, EventArgs e)
    {
        if (!slideMenu)
        {
            pnl_Slide.Height += 10;
            if (pnl_Slide.Height >= 225)
            {
                pnl_Slide.Height = 225;
                slideMenu = true;
                SlideMenu.Stop();
            }
        }
        else
        {
            pnl_Slide.Height -= 10;
            if (pnl_Slide.Height <= 44)
            {
                pnl_Slide.Height = 44;
                slideMenu = false;
                SlideMenu.Stop();
            }
        }
    }

    private void btn_Admin_Click(object? sender, EventArgs e)
    {
        SlideMenu.Start();
    }

    private void btn_AdminUsers_Click(object? sender, EventArgs e)
    {
        if (session.CurrentUser?.Role != UserRole.admin) return;
        adminUsers ??= new UsuariosAdminUc();
        addUserControl(adminUsers);
    }

    private void btn_AdminProducts_Click(object? sender, EventArgs e)
    {
        if (session.CurrentUser?.Role != UserRole.admin) return;
        adminProducts ??= new ProductosAdminUC();
        addUserControl(adminProducts);
    }

    private void btn_AdminClients_Click(object? sender, EventArgs e)
    {
        if (session.CurrentUser?.Role != UserRole.admin) return;
        adminClients ??= new ClientesAdminUC();
        addUserControl(adminClients);
    }

    private void btn_AdminBills_Click(object? sender, EventArgs e)
    {
        if (session.CurrentUser?.Role != UserRole.admin) return;
        adminBill ??= new FacturaAdminUC();
        addUserControl(adminBill);
    }

    private void pictureBox1_Click(object? sender, EventArgs e)
    {
    }

    private void btn_Config_Click(object? sender, EventArgs e)
    {
        configuracionUC ??= new ConfiguracionUC();
        addUserControl(configuracionUC);
    }
}

//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using Siticone_hrms;
//using Siticone_hrms.AppUserControl;
//using SiticoneNetFrameworkUI;


//namespace Siticone_hrms
//{
//    public partial class JeffnJessHRMgmtSystem : SiticoneEmptyForm

//    {
//        Dashboard dashboard = new Dashboard();
//        Employee employee = new Employee();
//        AttendanceRecord attendanceRecord = new AttendanceRecord();
//        Payroll payroll = new Payroll();
//        Reports report = new Reports();
//        Shift shift = new Shift();
//        PayrollConfigurationDashboard payrollConfiguratiodashboard = new PayrollConfigurationDashboard();


//        public JeffnJessHRMgmtSystem()
//        {
//            InitializeComponent();
//            this.FormBorderStyle = FormBorderStyle.Sizable;
//            this.MaximizeBox = true;
//            this.MinimizeBox = true;
//            this.ControlBox = true;

//            siticoneContentPanel1.AddContentToView("Dashboard", dashboard);
//            siticoneContentPanel1.AddContentToView("Employees", employee);
//            siticoneContentPanel1.AddContentToView("Attendance", attendanceRecord);
//            siticoneContentPanel1.AddContentToView("Payroll", payroll);
//            siticoneContentPanel1.AddContentToView("PayrollConfiguration", payrollConfigurationDashboard);
//            siticoneContentPanel1.AddContentToView("Reports", report);
//            siticoneContentPanel1.AddContentToView("Shift", shift);



//            siticoneContentPanel1.AfterNavigate += SiticoneContentPanel1_AfterNavigate;
//        }

//        private void SiticoneContentPanel1_AfterNavigate(object sender, SiticoneContentPanel.NavigationEventArgs e)
//        {
//            switch (e.NewView)
//            {
//                case "Dashboard":
//                siticoneContentPanel1.AddContentToView("Dashboard", dashboard);
//                    break;

//                case "Employees":
//                    siticoneContentPanel1.AddContentToView("Employees", employee);
//                    break;

//                case "Attendance":
//                    siticoneContentPanel1.AddContentToView("Attendance", attendanceRecord);
//                    break;
//                case "Payroll":
//                    siticoneContentPanel1.AddContentToView("Payroll", payroll);
//                    break;
//                case "PayrollConfiguration":
//                    siticoneContentPanel1.AddContentToView("PayrollConfiguration", payrollConfigurationdashboard);
//                    break;
//                case "Reports":
//                    siticoneContentPanel1.AddContentToView("Reports", report);
//                    break;
//                case "Shift":
//                    siticoneContentPanel1.AddContentToView("Shift", shift);
//                    break;

//            }

//        }

//        private void siticoneNavbar1_SelectedItemChanged(object sender, SiticoneNavbar.NavBarSelectionEventArgs e)
//        {

//        }

//        private void siticoneContentPanel1_Paint(object sender, PaintEventArgs e)
//        {

//        }
//    }
//}




using System;
using System.Drawing;
using System.Windows.Forms;
using Siticone_hrms.AppUserControl;
using SiticoneNetFrameworkUI;

namespace Siticone_hrms
{
    public partial class JeffnJessHRMgmtSystem : SiticoneEmptyForm
    {
        // Core Modules
        private Dashboard dashboard = new Dashboard();
        private Employee employee = new Employee();
        private AttendanceRecord attendanceRecord = new AttendanceRecord();
        private Payroll payroll = new Payroll();
        private Reports report = new Reports();
        private ShiftPolicies shiftPolicies = new ShiftPolicies();
        private PayrollConfigurationDashboard payrollConfigurationDashboard =
            new PayrollConfigurationDashboard();
        private LegalCompliance legalCompliance = new LegalCompliance();

        public JeffnJessHRMgmtSystem()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.ControlBox = true;

            
            siticoneContentPanel1.AddContentToView("Dashboard", dashboard);
            siticoneContentPanel1.AddContentToView("Employees", employee);
            siticoneContentPanel1.AddContentToView("Attendance", attendanceRecord);
            siticoneContentPanel1.AddContentToView("Payroll", payroll);
            siticoneContentPanel1.AddContentToView(
                "Payroll Configuration",
                payrollConfigurationDashboard
            );
            siticoneContentPanel1.AddContentToView("Reports", report);
            siticoneContentPanel1.AddContentToView("Shift and Policies", shiftPolicies);
            siticoneContentPanel1.AddContentToView("Legal Documents and Compliance", legalCompliance);

            siticoneContentPanel1.AfterNavigate += SiticoneContentPanel1_AfterNavigate;
        }

        private void SiticoneContentPanel1_AfterNavigate(
            object sender,
            SiticoneContentPanel.NavigationEventArgs e
        )
        {
            switch (e.NewView)
            {
                case "Dashboard":
                    siticoneContentPanel1.AddContentToView("Dashboard", dashboard);
                    break;

                case "Employees":
                    siticoneContentPanel1.AddContentToView("Employees", employee);
                    break;

                case "Attendance":
                    siticoneContentPanel1.AddContentToView("Attendance", attendanceRecord);
                    break;

                case "Payroll":
                    siticoneContentPanel1.AddContentToView("Payroll", payroll);
                    break;

                case "Payroll Configuration":
                    siticoneContentPanel1.AddContentToView(
                        "Payroll Configuration",
                        payrollConfigurationDashboard
                    );
                    break;

                case "Reports":
                    siticoneContentPanel1.AddContentToView("Reports", report);
                    break;

                case "Shift and Policies":
                    siticoneContentPanel1.AddContentToView("Shift and Policies", shiftPolicies);
                    break;

                case "Legal Documents and Compliance":
                    siticoneContentPanel1.AddContentToView("Legal Documents and Compliance", legalCompliance);
                    break;
            }
        }
        public void NavigateToModule(string viewName)
        {
            // Find the navbar item and select it
            foreach (var item in siticoneNavbar1.Items)
            {
                if (item.Text == viewName)
                {
                    siticoneNavbar1.SelectedItem = item;
                    break;
                }
            }
        }
        private void siticoneNavbar1_SelectedItemChanged(
            object sender,
            SiticoneNavbar.NavBarSelectionEventArgs e
        )
        {
        }

        private void siticoneContentPanel1_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}

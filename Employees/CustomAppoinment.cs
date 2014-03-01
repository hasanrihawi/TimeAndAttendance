using Employees.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Windows.Controls.ScheduleView;

namespace Employees
{
    class CustomAppoinment : Appointment
    {
        public Array values
        {

            get
            {
                return Enum.GetValues(typeof(Schedule_Type));
            }
        }
        //private Schedule_Type type;
        //public Schedule_Type Type
        //{
        //    get { return this.Storage<CustomAppoinment>().type; }
        //    set
        //    {
        //        var storage = this.Storage<CustomAppoinment>();

        //        if (storage.type != value)
        //        {
        //            storage.type = value;
        //            OnPropertyChanged(() => this.type);
        //        }
        //    }
        //}
        private Schedule_Type type;
        public Schedule_Type Type
        {
            get { return type; }
            set
            {
                type = value;
            }
        }
        //public override IAppointment Copy()
        //{
        //    var customAppointment = new CustomAppoinment();
        //    customAppointment.CopyFrom(this);
        //    return customAppointment;
        //}

        //public override void CopyFrom(IAppointment other)
        //{
        //    var customAppointment = other as CustomAppoinment;
        //    if (customAppointment != null)
        //    {
        //        this.type = customAppointment.type;
        //    }
        //    base.CopyFrom(other);
        //}

    }
}

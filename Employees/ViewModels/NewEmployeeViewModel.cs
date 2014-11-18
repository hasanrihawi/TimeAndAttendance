using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employees
{
    public class NewEmployeeViewModel : ViewModelBase
    {
        public NewEmployeeViewModel()
        {
            Enroller = new DPFP.Processing.Enrollment();
        }

        private bool ready =false;
        public bool Ready
        {
            get
            {
                return ready;
            }
            set
            {
                ready = value;
                raisePropertyChanged("Ready");
            }
        }
        public DPFP.Sample sample;

        private int neededSamples = 4;
        public int NeededSamples
        {
            get
            {
                return this.neededSamples;
            }
            set
            {
                if (value != this.neededSamples)
                {
                    this.neededSamples = value;
                    raisePropertyChanged("NeededSamples");
                }
            }
        }

        private DPFP.Processing.Enrollment enroller;
        public DPFP.Processing.Enrollment Enroller
        {
            get
            {
                return enroller;
            }
            set
            {
                enroller = value;
            }
        }

    }
}

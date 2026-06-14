using practice1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace practice1.ViewModel
{
    class ShipmentVM: ViewModelBase
    {
        private readonly PageModel _pageModel;

        public DateTime ShipmentTracking
        {
            get
            {
                return _pageModel.ShipmentDelivery;
            }
            set
            {
                _pageModel.ShipmentDelivery = value;
                OnPropertyChanged();
            }
        }

        public ShipmentVM()
        {
            _pageModel = new PageModel();
            ShipmentTracking = DateTime.Now;
        }
    }
}

using ERP.Desktop.Data;
using ERP.Desktop.Data.Entities;
using ERP.Desktop.Helpers;
using ERP.Desktop.Services;
using System.Collections.Generic;
using System.Windows;

namespace ERP.Desktop.ViewModels
{
    public class PartyViewModel : BaseViewModel
    {
        private readonly PartyService _partyService;

        public PartyViewModel(ERPDbContext context)
        {
            _partyService = new PartyService(context);
            SaveCommand = new RelayCommand(Save);
        }

        // ---------- Fields ----------
        private string _name;
        private string _partyType;
        private string _gstin;
        private int _stateCode;

        // ---------- Properties ----------
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public string PartyType
        {
            get => _partyType;
            set { _partyType = value; OnPropertyChanged(); }
        }

        public string GSTIN
        {
            get => _gstin;
            set { _gstin = value; OnPropertyChanged(); }
        }

        public int StateCode
        {
            get => _stateCode;
            set { _stateCode = value; OnPropertyChanged(); }
        }

        // ---------- State Master ----------
        public Dictionary<int, string> States { get; } =
            new Dictionary<int, string>
            {
                {27, "Maharashtra"},
                {24, "Gujarat"},
                {29, "Karnataka"},
                {33, "Tamil Nadu"},
                {09, "Uttar Pradesh"}
            };

        // ---------- Command ----------
        public RelayCommand SaveCommand { get; }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(Name) ||
                string.IsNullOrWhiteSpace(PartyType) ||
                StateCode <= 0)
            {
                MessageBox.Show("Please enter all required fields");
                return;
            }

            var party = new Party
            {
                Name = Name,
                PartyType = PartyType,
                GSTIN = GSTIN,
                StateCode = StateCode
            };

            _partyService.CreateParty(party);

            MessageBox.Show("Party saved successfully",
                            "Success",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

            // Clear form
            Name = "";
            PartyType = "";
            GSTIN = "";
            StateCode = 0;
        }
    }
}

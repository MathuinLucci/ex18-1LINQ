using System.Drawing.Text;
using System.Security.Cryptography.X509Certificates;

namespace InventoryMaintenance
{
    public partial class frmInventoryMaint : Form
    {
        public frmInventoryMaint()
        {
            InitializeComponent();
            this.CancelButton = btnExit;
        }

        private List<InventoryItem> items = null!;

        private void frmInventoryMaint_Load(object sender, EventArgs e)
        {
            items = InventoryDB.GetItems();
            LoadComboBox();
            FillItemListBox();
        }

        private void LoadComboBox()
        {
            cboFilterBy.DataSource = new string[] {
                "All", "Under $10", "$10 to $50", "Over $50"
            };

            cboSortBy.DataSource = new string[]
            {
              "ItemNo", "Item", "Price"
            };
        }
        private void FillItemListBox()
        {
            lstItems.Items.Clear();

            string filter = cboFilterBy.Text;
            string sortBy = cboSortBy.Text;
            IEnumerable<InventoryItem> filteredItems = null!;

            // add items to the filteredItems collection based on FilterBy value
            if (filter == "All")
            {
                filteredItems =
                    from item in items
                    select item;
            }

            else if (filter == "Under $10")
            {
                filteredItems =
                from item in items
                where item.Price < 10m
                select item;
            }

            else if (filter == "$10 to $50")
            {
                filteredItems =
                    from item in items
                    where (item.Price >= 10m) && (item.Price <= 50m)
                    select item;
            }

            else if (filter == "Over $50")
            {
                filteredItems =
                    from item in items
                    where item.Price > 50m
                    select item;
            }

            //add items to the filteredItems collection based on SortBy value

            if (sortBy == "ItemNo")
            {
                filteredItems =
                    from item in filteredItems
                    orderby item.ItemNo
                    select item;
            }
            else if (sortBy == "Item")
            {
                filteredItems =
                    from item in filteredItems
                    orderby item.Description
                    select item;
            }
            else if (sortBy == "Price")
            {
                filteredItems =
                    from item in filteredItems
                    orderby item.Price
                    select item;
            }


            // change code to loop the filteredItems collection
            foreach (InventoryItem item in filteredItems)
            {
                lstItems.Items.Add(item.GetDisplayText());
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmNewItem newItemForm = new();
            InventoryItem item = newItemForm.GetNewItem();
            if (item != null)
            {
                items.Add(item);
                InventoryDB.SaveItems(items);
                FillItemListBox();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int i = lstItems.SelectedIndex;

            if (i == -1)
            {
                MessageBox.Show("Please select an item to delete.", "No item selected");
            }
            else
            {
                InventoryItem item = items[i];

                string message = $"Are you sure you want to delete {item.Description}?";
                DialogResult result =
                    MessageBox.Show(message, "Confirm Delete",
                    MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    items.Remove(item);
                    InventoryDB.SaveItems(items);
                    FillItemListBox();
                }
            }
        }
        private void cboFilterBy_SelectedIndexChanged(object sender, EventArgs e) => FillItemListBox();

        private void btnExit_Click(object sender, EventArgs e) => this.Close();

        private void cboSortBy_SelectedIndexChanged(object sender, EventArgs e)=> FillItemListBox();
    }
}
namespace AdvancedBudgetManagerCore.model.dto {
    public class IncomeTypeDto {
        private int id;
        private string name;

        public IncomeTypeDto(int id, string name) {
            this.id = id;
            this.name = name;
        }

        public IncomeTypeDto(string name) {
            this.name = name;
        }

        public int Id {
            get { return this.id; }
            set { this.id = value; }
        }

        public string Name {
            get { return this.name; }
            set { this.name = value; }
        }
    }
}

namespace AdvancedBudgetManagerCore.model.dto {
    public class IncomeTypeDto {
        private long id;
        private string name;

        public IncomeTypeDto(long id, string name) {
            this.id = id;
            this.name = name;
        }

        public long Id {
            get { return this.id; }
            set { this.id = value; }
        }

        public string Name {
            get { return this.name; }
            set { this.name = value; }
        }
    }
}

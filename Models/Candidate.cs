namespace VotingSystem.Models
{
    public class Candidate
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Votes { get; set; }

        public Candidate(int id, string name, string description)
        {
            Id = id;
            Name = name;
            Description = description;
            Votes = 0;
        }

        public override string ToString()
        {
            return $"{Id}. {Name} — {Description}";
        }
    }
}
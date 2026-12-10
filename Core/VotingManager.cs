using System.Collections.Generic;
using VotingSystem.Models;

namespace VotingSystem.Core
{
    public class VotingManager
    {
        private List<Candidate> _candidates;

        public VotingManager()
        {
            _candidates = new List<Candidate>
            {
                new Candidate(1, "Анна Иванова", "Кандидат от партии прогресса"),
                new Candidate(2, "Пётр Сидоров", "Кандидат от партии стабильности"),
                new Candidate(3, "Мария Петрова", "Независимый кандидат"),
                new Candidate(4, "Иван Смирнов", "Кандидат от партии развития")
            };
        }

        public List<Candidate> GetCandidates()
        {
            return _candidates;
        }
        public bool Vote(int candidateId)
        {
            var candidate = _candidates.Find(c => c.Id == candidateId);
            if (candidate == null)
            {
                return false;
            }
            candidate.Votes++;
            return true;
        }
        public List<Candidate> GetResults()
        {
            var results = new List<Candidate>(_candidates);
            results.Sort((a, b) => b.Votes.CompareTo(a.Votes));
            return results;
        }
    }
}
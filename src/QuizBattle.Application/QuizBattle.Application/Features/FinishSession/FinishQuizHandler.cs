using QuizBattle.Application.Interfaces;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
namespace QuizBattle.Application.Features.FinishSession;

public class FinishQuizHandler
{
    private readonly ISessionRepository _sessions;

    public FinishQuizHandler(ISessionRepository sessions)
    {
        _sessions = sessions;
    }
    
    public async Task<FinishQuizResult> Handle(FinishQuizCommand cmd, CancellationToken ct)
    {
        //1, Hämtar Session
        var session = await _sessions.GetByIdAsync(cmd.sessionId, ct)
          ??  throw new ArgumentException("Session not found.", nameof(cmd.sessionId));
        
        // 2. Avsluta via Domain
        session.Finish(DateTime.UtcNow);
        
        // 3. Uppdatera via Repository
        await _sessions.UpdateAsync(session, ct);
        
        // 4. Returnera Resultat
        return new FinishQuizResult(
            session.QuestionCount,
            session.Answers.Count(a => a.IsCorrect),
            session.Score);
    }
}
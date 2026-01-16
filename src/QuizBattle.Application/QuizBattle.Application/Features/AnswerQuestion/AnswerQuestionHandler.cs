using QuizBattle.Application.Interfaces;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
namespace QuizBattle.Application.Features.AnswerQuestion;

public class AnswerQuestionHandler
{
    private readonly ISessionRepository _session;
    private readonly IQuestionRepository _question;
    
    public AnswerQuestionHandler(
        ISessionRepository session,
        IQuestionRepository question)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _question = question ?? throw new ArgumentNullException(nameof(question));
    }

    public async Task<AnswerQuestionResult> Handle(AnswerQuestionCommand command, CancellationToken ct = default)
    {
        // 1, Hämtaa session
        var session = await _session.GetByIdAsync(command.SessionId, ct)
            ?? throw new InvalidOperationException("Session not found.");
        
        // 2, Hämta fråga
        var question = await _question.GetByCodeAsync(command.QuestionCode, ct)
                       ?? throw new InvalidOperationException("Question not found.");
        
        // 3, låt domämännet hantera svaret
        session.SubmitAnswer(question,
            command.SelectedChoiceCode,
            DateTime.UtcNow);
        
        // 4, Updatera session
        await _session.UpdateAsync(session, ct);
        
        // 5, returnera resultat
        var lastAnswer = session.Answers.Last();
        
        return new AnswerQuestionResult(lastAnswer.IsCorrect,session.Score);


    }
}
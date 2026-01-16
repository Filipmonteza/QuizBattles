using System.Security.Cryptography;
using QuizBattle.Application.Interfaces;
using QuizBattle.Domain;
namespace QuizBattle.Application.Features.StartSession;

public sealed class StartQuizHandler
{
    private readonly IQuestionRepository _questions;
    private readonly ISessionRepository _sessions;

    public StartQuizHandler(IQuestionRepository questions,
        ISessionRepository sessions)
    {
        _questions = questions;
        _sessions = sessions;
    }
  
    public async Task<StartQuizResult> HandleAsync(
        StartQuizCommand command,
        CancellationToken ct = default)
    {
        if (command.QuestionCount <= 0)
        {
            throw new ArgumentException(
                "Question count must be greater than zero.",
                nameof(command.QuestionCount));
        }
        var questions = await _questions.GetRandomAsync(
            command.Category,
            command.Difficulty,
            command.QuestionCount,
            ct);

        var session = QuizSession.Create(command.QuestionCount);
        
        await _sessions.SaveAsync(session, ct);
        
        return new StartQuizResult(session.Id, questions);
    }
}

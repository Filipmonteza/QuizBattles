using QuizBattle.Domain;

namespace QuizBattle.Application.Features.StartSession;

public sealed record StartQuizResult(Guid SessionsId, IReadOnlyList<Question> Questions);

    
    
    

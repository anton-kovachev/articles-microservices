namespace Auth.Domain.Users.Events;
    
public record ResetPasswordTokenGenerated(User user, string ResetPasswordToken);

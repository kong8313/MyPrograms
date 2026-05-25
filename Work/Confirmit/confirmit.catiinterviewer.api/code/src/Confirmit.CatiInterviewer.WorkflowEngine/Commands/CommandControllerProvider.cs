using System.Linq;
using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Dialer;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands
{
    public class CommandControllerProvider
    {
        public static readonly ICommandController[] Controllers =
        {
            new CompleteInterviewCommand(),
            new OpenendReviewCommand(),
            new StartRecordingCommand(),
            new UpdateBreakIntentCommand(),
            new SetInterviewLanguageCommand(),
            new SelectTaskChoiceCommand(),
            new ReturnFromTaskChoiceCommand(),
            new SelectDialTypeCommand(),
            new UpdateTaskChoiceIntentCommand(),
            new SelectSurveyCommand(),
            new SelectInterviewCommand(),
            new CreateInterviewCommand(),
            new CommitInterviewStartCommand(),
            new ClearMessageStateCommand(),
            new ConfirmCommand(),
            new ConfigureTelephonyCommand(),
            new DialCommand(),
            new RedialCommand(),
            new HangupCommand(),
            new ConfirmSubOperationCommand(),
            new StartPlaybackCommand(),
            new StopPlaybackCommand(),
            new PauseOrResumePlaybackComand(),
            new TransferStartCommand(),
            new TransferConfigureCommand(),
            new TransferCancelCommand(),
            new TransferCompleteCommand(),
            new TerminateSessionCommand(),
            new ClearSupervisorMessageCommand(),
            new SoftphoneClientLoginFailedCommand(),
            new SoftphoneClientLoginSucceedCommand()
        };

        public ICommandController Get(string type)
        {
            return Controllers.Single(x => x.Type == type);
        }
    }
}
namespace PawsOff.Input
{
    public abstract class BaseColleague
    {
        protected GameUIMediator _mediator;

        public BaseColleague(GameUIMediator mediator)
        {
            _mediator = mediator;
        }
    }
}

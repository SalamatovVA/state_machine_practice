

public class triangleStateFactory
{
    stateManager _context;

    public triangleStateFactory(stateManager currentContext)
    {
        _context = currentContext;
    }

    public baseState Idle()
    {
        return new idleState(_context, this);
    }
    public baseState Move()
    {
        return new movingState(_context, this);
    }
    public baseState Attack()
    {
        return new attackingState(_context, this);
    }

}

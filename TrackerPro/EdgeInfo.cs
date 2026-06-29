namespace TrackerPro;

public readonly struct EdgeInfo
{
	public readonly int upstream;

	public readonly NodeRef parentNode;

	public readonly string name;

	public readonly bool backEdge;

	internal EdgeInfo(int upstream, NodeRef parentNode, string name, bool backEdge)
	{
		this.upstream = upstream;
		this.parentNode = parentNode;
		this.name = name;
		this.backEdge = backEdge;
	}
}

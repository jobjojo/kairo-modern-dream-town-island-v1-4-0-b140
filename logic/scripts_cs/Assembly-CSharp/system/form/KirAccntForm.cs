using form;
using java.util;

namespace system.form;

public class KirAccntForm : MyFormBase
{
	private static KirAccntForm kirAccnt_;

	public const int FORMID_KIRACCNT = 914;

	private static string domein_;

	private string[] kirAccntUsrData_;

	private string[] kirAccntInstAppList_;

	private string kirAccntMyFriId_;

	private string kirAccntName_;

	private int kirAccntAvtrId_;

	private string[] kirAccntFriList_;

	private const int KA_INST_APP = 0;

	private const int KA_KL_DATA = 1;

	private const int KA_FRI_DATA = 2;

	private const int KL_FRI_ID = 0;

	private const int KL_NAME = 1;

	private const int KL_AVTR_ID = 2;

	public static bool procFlg_;

	public override string ToString()
	{
		return null;
	}

	private KirAccntForm()
		: base(0)
	{
	}

	public static KirAccntForm GetInstance()
	{
		return null;
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public void GetUsrData()
	{
	}

	private byte[] GetUsrDataFrmSrv()
	{
		return null;
	}

	private string[] RemakeInstAppList(string[] inData)
	{
		return null;
	}

	public bool isRecvKirAccntData()
	{
		return false;
	}

	public int[] GetKirInstPidList()
	{
		return null;
	}

	public bool isInstall(int pid)
	{
		return false;
	}

	public string GetKirMyFriId()
	{
		return null;
	}

	public bool isRecvKirAccntFriList()
	{
		return false;
	}

	public Vector GetKirAccntFriList()
	{
		return null;
	}
}

using Google.Play.Review;
using System.Collections;

public class IARManager : Singleton<IARManager>
{
    ReviewManager _reviewManager;
    PlayReviewInfo _playReviewInfo;

    public void RequestReview()
    {
        StartCoroutine(CRequestReview());
    }

    IEnumerator CRequestReview()
    {
        _reviewManager = new ReviewManager();

        var requestFlowOperation = _reviewManager.RequestReviewFlow();
        yield return requestFlowOperation;
        if (requestFlowOperation.Error != ReviewErrorCode.NoError)
        {
            GLog.LogSucces("Failed requesting review!");
            yield break;
        }
        _playReviewInfo = requestFlowOperation.GetResult();

        yield return null;

        var launchFlowOperation = _reviewManager.LaunchReviewFlow(_playReviewInfo);
        yield return launchFlowOperation;
        _playReviewInfo = null; // Reset the object
        if (launchFlowOperation.Error != ReviewErrorCode.NoError)
        {
            GLog.LogSucces("Failed requesting review!");
            yield break;
        }
        GLog.LogSucces("Requested review!");
        GRating.FinishedRating();
        // The flow has finished. The API does not indicate whether the user
        // reviewed or not, or even whether the review dialog was shown. Thus, no
        // matter the result, we continue our app flow.
    }
}
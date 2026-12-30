#import <GameKit/GameKit.h>

extern "C" UIViewController *UnityGetGLViewController(void);
extern "C" void UnitySendMessage(const char *, const char *, const char *);

static NSString *const ranking = @"com.dongjae.skeleton.ranking";
static BOOL pendingBoard;

@interface SkeletonDashboard : NSObject<GKGameCenterControllerDelegate>
@end

@implementation SkeletonDashboard
- (void)gameCenterViewControllerDidFinish:(GKGameCenterViewController *)controller {
    [controller dismissViewControllerAnimated:YES completion:nil];
}
@end

static void ShowBoard() {
    pendingBoard = NO;
    UIViewController *host = UnityGetGLViewController();
    if (host.presentedViewController) return;
    static SkeletonDashboard *delegate = [SkeletonDashboard new];
    GKGameCenterViewController *board = [[GKGameCenterViewController alloc]
        initWithLeaderboardID:ranking playerScope:GKLeaderboardPlayerScopeGlobal
        timeScope:GKLeaderboardTimeScopeAllTime];
    board.gameCenterDelegate = delegate;
    [host presentViewController:board animated:YES completion:nil];
}

extern "C" void SkeletonLogin(int show) {
    GKLocalPlayer *player = GKLocalPlayer.localPlayer;
    if (show) pendingBoard = YES;
    if (player.authenticated) {
        if (pendingBoard) ShowBoard();
        return;
    }
    if (!show && player.authenticateHandler) return;
    player.authenticateHandler = ^(UIViewController *login, NSError *error) {
        dispatch_async(dispatch_get_main_queue(), ^{
            if (login) {
                [UnityGetGLViewController() presentViewController:login animated:YES completion:nil];
            } else if (pendingBoard && GKLocalPlayer.localPlayer.authenticated) {
                ShowBoard();
            } else if (pendingBoard) {
                pendingBoard = NO;
                UnitySendMessage("LeaderBoard", "GameCenterResult", "LOGIN_FAIL");
            }
        });
    };
}

extern "C" void SkeletonScore(int score) {
    GKLocalPlayer *player = GKLocalPlayer.localPlayer;
    if (!player.authenticated) return;
    [GKLeaderboard submitScore:score context:0 player:player leaderboardIDs:@[ranking]
        completionHandler:^(NSError *error) {
            dispatch_async(dispatch_get_main_queue(), ^{
                UnitySendMessage("LeaderBoardManager", "GameCenterResult",
                    error ? "ADD_FAIL_SCORE" : "ADD_SUCCESS_SCORE");
            });
        }];
}

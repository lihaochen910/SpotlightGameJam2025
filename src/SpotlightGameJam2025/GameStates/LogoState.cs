using Foster.Framework;
using Foster.Framework.MicroThreading;
using SpotlightGameJam2025.UI;


namespace SpotlightGameJam2025;

// TODO: 展示游戏框架图片，等等
public class LogoState : GameState {

	private PanelGameLogo _gameLogo;
	private MicroThread _microThread;

	public LogoState( IServiceRegistry registry ) : base( registry ) {
		_gameLogo = new PanelGameLogo();
	}

	public override void Enter() {
		UiStage.MenuLayer.AddElement( _gameLogo );
		Game.AddMicroThreadTask( Coroutine );
	}

	public override void Exit() {
		_gameLogo.Remove();
	}

	private async Task Coroutine() {
		UiStage.SetFadeColor( Color.Black );
		await MicroThreadWaitForSeconds( 1f );
		
		UiStage.FadeOut( 0.5f );
		await MicroThreadWaitForSeconds( 0.5f );
		
		await MicroThreadWaitForSeconds( 2.5f );
		
		UiStage.FadeIn( 0.5f, Color.Black );
		await MicroThreadWaitForSeconds( 0.5f );

		SetGameState( Game.EGameState.Title );
	}
	
}

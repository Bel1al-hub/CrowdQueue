import './Header.css';

function Header({ username, onLogout }) {
  return (
    <header className="header">
      <div className="header__brand">
        <span className="header__logo" aria-hidden="true">♪</span>
        <span className="header__title">CrowdQueue</span>
      </div>

      <div className="header__status" title="Список обновляется автоматически каждые 4 секунды">
        <span className="header__live-dot" aria-hidden="true" />
        <span className="header__live-label">в эфире</span>
      </div>

      <div className="header__user">
        <span className="header__username">{username}</span>
        <button className="header__logout" type="button" onClick={onLogout}>
          Выйти
        </button>
      </div>
    </header>
  );
}

export default Header;

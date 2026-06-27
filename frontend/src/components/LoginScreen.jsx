import { useState } from 'react';
import './LoginScreen.css';

function LoginScreen({ onLogin, isSubmitting, errorMessage }) {
  const [username, setUsername] = useState('');

  function handleSubmit(event) {
    event.preventDefault();
    if (!username.trim() || isSubmitting) {
      return;
    }
    onLogin(username);
  }

  return (
    <div className="login-screen">
      <div className="login-screen__card">
        <p className="login-screen__eyebrow">Совместный плейлист</p>
        <h1 className="login-screen__title">CrowdQueue</h1>
        <p className="login-screen__subtitle">
          Предлагайте треки и голосуйте за очередь вместе с остальными участниками —
          список обновляется в реальном времени.
        </p>

        <form className="login-screen__form" onSubmit={handleSubmit} noValidate>
          <label className="login-screen__label" htmlFor="username">
            Как вас представить?
          </label>
          <input
            id="username"
            name="username"
            className="login-screen__input"
            type="text"
            placeholder="Например, Женя"
            value={username}
            onChange={(event) => setUsername(event.target.value)}
            maxLength={24}
            autoComplete="off"
            autoFocus
          />

          {errorMessage && (
            <p className="login-screen__error" role="alert">
              {errorMessage}
            </p>
          )}

          <button className="login-screen__submit" type="submit" disabled={isSubmitting}>
            {isSubmitting ? 'Входим…' : 'Войти в очередь'}
          </button>
        </form>
      </div>
    </div>
  );
}

export default LoginScreen;

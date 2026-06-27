import { useEffect, useRef, useState } from 'react';
import * as api from './api.js';
import LoginScreen from './components/LoginScreen.jsx';
import Header from './components/Header.jsx';
import StatsPanel from './components/StatsPanel.jsx';
import AddTrackForm from './components/AddTrackForm.jsx';
import TrackList from './components/TrackList.jsx';
import './App.css';

const USERNAME_STORAGE_KEY = 'crowdqueue:username';
const POLL_INTERVAL_MS = 4000;
const EMPTY_STATS = { trackCount: 0, participantCount: 0, totalVotes: 0 };

function hasSavedUsername() {
  return Boolean(window.localStorage.getItem(USERNAME_STORAGE_KEY));
}

function App() {
  // Если в localStorage уже есть сохранённое имя, на первом рендере сразу
  // показываем экран загрузки, а не форму входа — это даёт восстановлению
  // сессии шанс отработать незаметно, без "мигания" формы логина.
  const [isRestoringSession, setIsRestoringSession] = useState(hasSavedUsername);

  const [username, setUsername] = useState(null);
  const [tracks, setTracks] = useState([]);
  const [stats, setStats] = useState(EMPTY_STATS);

  const [isLoggingIn, setIsLoggingIn] = useState(false);
  const [loginError, setLoginError] = useState(null);

  const [isAddingTrack, setIsAddingTrack] = useState(false);
  const [addTrackError, setAddTrackError] = useState(null);

  //Ошибка опроса сервера показывается баннером, но не блокирует интерфейс —
  //следующий тик поллинга может всё исправить сам
  const [connectionError, setConnectionError] = useState(null);

  //Защита от наложения двух запросов поллинга друг на друга, если сервер
  //вдруг ответит дольше, чем длится интервал между тиками.
  const isPollingRef = useRef(false);

  async function handleLogin(rawUsername) {
    const trimmed = rawUsername.trim();
    setLoginError(null);
    setIsLoggingIn(true);
    try {
      const session = await api.login(trimmed);
      setUsername(session.username);
      setTracks(session.tracks);
      setStats(session.stats);
      window.localStorage.setItem(USERNAME_STORAGE_KEY, session.username);
    } catch (error) {
      setLoginError(error.message);
    } finally {
      setIsLoggingIn(false);
    }
  }

  function handleLogout() {
    window.localStorage.removeItem(USERNAME_STORAGE_KEY);
    setUsername(null);
    setTracks([]);
    setStats(EMPTY_STATS);
    setConnectionError(null);
  }

  async function handleAddTrack(title, artist) {
    setAddTrackError(null);
    setIsAddingTrack(true);
    try {
      const snapshot = await api.createTrack(title, artist, username);
      setTracks(snapshot.tracks);
      setStats(snapshot.stats);
      return true;
    } catch (error) {
      setAddTrackError(error.message);
      return false;
    } finally {
      setIsAddingTrack(false);
    }
  }

  async function handleVote(trackId, direction) {
    try {
      const snapshot = await api.voteForTrack(trackId, username, direction);
      setTracks(snapshot.tracks);
      setStats(snapshot.stats);
      setConnectionError(null);
    } catch (error) {
      setConnectionError(error.message);
    }
  }

  async function handleDelete(trackId) {
    try {
      const snapshot = await api.deleteTrack(trackId, username);
      setTracks(snapshot.tracks);
      setStats(snapshot.stats);
      setConnectionError(null);
    } catch (error) {
      setConnectionError(error.message);
    }
  }

  //Восстановление сессии при повторном открытии страницы. Все обновления
  //состояния выполняются внутри then/catch/finally (то есть уже после
  //завершения сетевого запроса), а не синхронно в теле эффекта
  useEffect(() => {
    const savedUsername = window.localStorage.getItem(USERNAME_STORAGE_KEY);
    if (!savedUsername) {
      return undefined;
    }

    let isCancelled = false;

    api
      .login(savedUsername)
      .then((session) => {
        if (isCancelled) {
          return;
        }
        setUsername(session.username);
        setTracks(session.tracks);
        setStats(session.stats);
      })
      .catch(() => {
        if (!isCancelled) {
          window.localStorage.removeItem(USERNAME_STORAGE_KEY);
        }
      })
      .finally(() => {
        if (!isCancelled) {
          setIsRestoringSession(false);
        }
      });

    return () => {
      isCancelled = true;
    };
  }, []);

  //Поллинг: пока участник вошёл в систему, раз в 4 секунды запрашиваем
  //актуальный список треков и статистику — так все участники видят
  //изменения друг друга почти в реальном времени без WebSocket
  useEffect(() => {
    if (!username) {
      return undefined;
    }

    const intervalId = window.setInterval(() => {
      if (isPollingRef.current) {
        return;
      }
      isPollingRef.current = true;

      api
        .fetchPlaylist(username)
        .then((snapshot) => {
          setTracks(snapshot.tracks);
          setStats(snapshot.stats);
          setConnectionError(null);
        })
        .catch((error) => {
          setConnectionError(error.message);
        })
        .finally(() => {
          isPollingRef.current = false;
        });
    }, POLL_INTERVAL_MS);

    return () => window.clearInterval(intervalId);
  }, [username]);

  if (isRestoringSession) {
    return (
      <div className="app-loading" aria-live="polite">
        CrowdQueue
      </div>
    );
  }

  if (!username) {
    return <LoginScreen onLogin={handleLogin} isSubmitting={isLoggingIn} errorMessage={loginError} />;
  }

  return (
    <div className="app">
      <Header username={username} onLogout={handleLogout} />

      {connectionError && (
        <p className="app__connection-banner" role="alert">
          {connectionError}
        </p>
      )}

      <main className="app__main">
        <section className="app__queue" aria-label="Очередь треков">
          <TrackList tracks={tracks} username={username} onVote={handleVote} onDelete={handleDelete} />
        </section>

        <aside className="app__sidebar">
          <StatsPanel stats={stats} />
          <AddTrackForm onAddTrack={handleAddTrack} isSubmitting={isAddingTrack} errorMessage={addTrackError} />
        </aside>
      </main>
    </div>
  );
}

export default App;

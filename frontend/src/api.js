//Базовый адрес backend задаётся через переменную окружения Vite
//(см. .env.example) и по умолчанию указывает на локальный ASP.NET Core API
//из папки backend/CrowdQueue.Api (порт зафиксирован в Properties/launchSettings.json)
const DEFAULT_API_BASE_URL = 'http://localhost:5080/api';
const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || DEFAULT_API_BASE_URL;

//Общая функция для всех запросов к API: подставляет базовый адрес,
//разбирает JSON-ответ и превращает ошибки сервера (4xx/5xx) и сетевые
//сбои в обычные JS-исключения с понятным пользователю текстом
async function request(path, options = {}) {
  let response;

  try {
    response = await fetch(`${API_BASE_URL}${path}`, {
      headers: { 'Content-Type': 'application/json' },
      ...options,
    });
  } catch {
    throw new Error('Не удалось связаться с сервером. Проверьте, что backend запущен.');
  }

  const rawText = await response.text();
  let data = null;
  if (rawText) {
    try {
      data = JSON.parse(rawText);
    } catch {
      data = null;
    }
  }

  if (!response.ok) {
    const message = data?.message ?? `Сервер ответил с ошибкой (${response.status}).`;
    throw new Error(message);
  }

  return data;
}

//Вход по имени участника. Сервер сразу возвращает текущий снимок плейлиста
export function login(username) {
  return request('/session', {
    method: 'POST',
    body: JSON.stringify({ username }),
  });
}

//Получить отсортированный список треков и статистику. Используется при поллинге
export function fetchPlaylist(username) {
  const query = username ? `?username=${encodeURIComponent(username)}` : '';
  return request(`/playlist${query}`);
}

//Добавить трек в общую очередь
export function createTrack(title, artist, username) {
  return request('/tracks', {
    method: 'POST',
    body: JSON.stringify({ title, artist, username }),
  });
}

//Проголосовать за трек. direction: 1 — за, -1 — против
export function voteForTrack(trackId, username, direction) {
  return request(`/tracks/${encodeURIComponent(trackId)}/vote`, {
    method: 'POST',
    body: JSON.stringify({ username, direction }),
  });
}

//Удалить трек (доступно только автору)
export function deleteTrack(trackId, username) {
  const query = `?username=${encodeURIComponent(username)}`;
  return request(`/tracks/${encodeURIComponent(trackId)}${query}`, {
    method: 'DELETE',
  });
}

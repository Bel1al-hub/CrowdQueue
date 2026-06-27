import TrackItem from './TrackItem.jsx';
import './TrackList.css';

function TrackList({ tracks, username, onVote, onDelete }) {
  if (tracks.length === 0) {
    return (
      <div className="track-list track-list--empty">
        <p className="track-list__empty-title">Очередь пока пуста</p>
        <p className="track-list__empty-subtitle">Будьте первым — предложите трек справа.</p>
      </div>
    );
  }

  return (
    <ol className="track-list" aria-label="Очередь треков">
      {tracks.map((track, index) => (
        <TrackItem
          key={track.id}
          track={track}
          rank={index + 1}
          isOwn={track.addedBy === username}
          onVote={onVote}
          onDelete={onDelete}
        />
      ))}
    </ol>
  );
}

export default TrackList;

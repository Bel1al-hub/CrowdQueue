import './StatsPanel.css';

function StatsPanel({ stats }) {
  const items = [
    { label: 'Треков в очереди', value: stats.trackCount },
    { label: 'Участников', value: stats.participantCount },
    { label: 'Голосов отдано', value: stats.totalVotes },
  ];

  return (
    <section className="stats-panel" aria-label="Статистика плейлиста">
      {items.map((item) => (
        <div className="stats-panel__tile" key={item.label}>
          <span className="stats-panel__value">{item.value}</span>
          <span className="stats-panel__label">{item.label}</span>
        </div>
      ))}
    </section>
  );
}

export default StatsPanel;

import { useState, useEffect } from 'react';

function splitTech(techStack) {
  return (techStack ?? '')
    .split(',')
    .map((t) => t.trim())
    .filter(Boolean);
}

function isHttpUrl(url) {
  if (!url) return false;
  return /^https?:\/\//i.test(url.trim());
}

function App() {
  const [projects, setProjects] = useState([]);
  const [filter, setFilter] = useState('');
  const [activeTech, setActiveTech] = useState('');

  useEffect(() => {
    fetch('/api/projects')
      .then((response) => {
        if (!response.ok) {
          throw new Error(`HTTP error! Status: ${response.status}`);
        }
        return response.json();
      })
      .then((data) => {
        setProjects(data);
      })
      .catch((error) => {
        console.error('Failed to load projects:', error);
      });
  }, []);

  const allTech = projects.flatMap((p) => splitTech(p.techStack));
  const techOptions = [...new Set(allTech)].sort();

  const normalizedFilter = filter.trim().toLowerCase();
  const filtered = projects.filter((p) => {
    const matchesText =
      p.title.toLowerCase().includes(normalizedFilter) ||
      (p.techStack ?? '').toLowerCase().includes(normalizedFilter);

    const matchesTech =
      activeTech === '' || splitTech(p.techStack).includes(activeTech);

    return matchesText && matchesTech;
  });

  return (
    <div className="widget">
      <h1>Project Filter</h1>
      <p className="widget-subtitle">
        Search and filter your projects instantly by title or technology
      </p>

      <input
        type="text"
        placeholder="Filter by title or tech stack"
        value={filter}
        onChange={(e) => setFilter(e.target.value)}
      />

      <div>
        <button
          type="button"
          aria-pressed={activeTech === ''}
          onClick={() => setActiveTech('')}
        >
          All
        </button>
        {techOptions.map((tech) => (
          <button
            key={tech}
            type="button"
            aria-pressed={activeTech === tech}
            onClick={() => setActiveTech(tech)}
          >
            {tech}
          </button>
        ))}
      </div>

      <p>
        {filtered.length === 0
          ? 'No projects found'
          : `${filtered.length} ${filtered.length === 1 ? 'project' : 'projects'} found`}
      </p>

      <div className="project-grid">
        {filtered.map((p) => (
          <article key={p.id} className="project-card">
            <h2>{p.title}</h2>
            <p>
              {p.roleName} &bull; {p.techStack}
            </p>
            {p.description && <p>{p.description}</p>}
            {(isHttpUrl(p.gitHubUrl) || isHttpUrl(p.liveDemoUrl)) && (
              <div>
                {isHttpUrl(p.gitHubUrl) && (
                  <a
                    href={p.gitHubUrl}
                    target="_blank"
                    rel="noopener noreferrer"
                  >
                    GitHub
                  </a>
                )}
                {isHttpUrl(p.liveDemoUrl) && (
                  <a
                    href={p.liveDemoUrl}
                    target="_blank"
                    rel="noopener noreferrer"
                  >
                    Live Demo
                  </a>
                )}
              </div>
            )}
          </article>
        ))}
      </div>
    </div>
  );
}

export default App;
import {useState , useEffect} from 'react';

function App(){
  const[projects , setProjects] = useState([]);
  const [filter, setFilter] = useState('');

  useEffect (() => {
     fetch ('/api/projects')
     .then ((response) => {
      if(!response.ok){
        throw new Error (`HTTP error! Status : ${response.status}`);
      }
      return response.json();
     })
     .then((data) => {
       setProjects(data);
     })
     .catch((error) =>{
       console.error('Failed to load projects:' , error);
     });
  },[]);

  const normalizedFilter = filter.trim().toLowerCase();
  const filtered = projects.filter(
    (p) =>
      p.title.toLowerCase().includes(normalizedFilter) ||
      p.techStack.toLowerCase().includes(normalizedFilter)
  );

  return (
    <div>
      <h1>My Projects</h1>
      <input 
      type = "text"
      placeholder = "Filter by title or tech stack"
      value = {filter}
      onChange = {(e) => setFilter(e.target.value)}
      /> 
      <ul>
        {filtered.map((p) => (
          <li key={p.id}>
            {p.title} - {p.techStack}
          </li>
        ))}
      </ul>
    </div>
  )
    
}
export default App;

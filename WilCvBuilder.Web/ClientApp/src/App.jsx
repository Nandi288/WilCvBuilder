import {useState , useEffect} from 'react';

function App(){
  const[projects , setProjects] = useState([]);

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

  return (
    <div>
      <h1>My Projects</h1>
      <ul>
        {projects.map((p) => (
          <li key={p.id}>
            {p.title} - {p.techStack}
          </li>
        ))}
      </ul>
    </div>
  );
    
}
export default App;

// app.js - version simple

// 1. Récupérer la div par son id
const root = document.getElementById('root');

// 2. Créer un <h1> et y mettre du texte
const h1 = document.createElement('h1');
h1.textContent = 'Bienvenue au premier atelier';

// 3. Créer un <p> et y mettre du texte
const p = document.createElement('p');
p.textContent = 'Mon paragraphe';

// 4. Ajouter les éléments au <div>
root.append(h1, p);

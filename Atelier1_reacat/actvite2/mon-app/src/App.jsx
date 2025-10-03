import { useState } from 'react'
import reactLogo from './assets/react.svg'
import viteLogo from '/vite.svg'
import './App.css'

function App() {
  let x="bonjour"
  var y="tout "
  const z="le monde"
  const expression="<p>1+1={1+1}</p>"
  var nom = <h2> Amine </h2>  
var prenom = < h2> JENDOUBI</h2>  
const user = { 
prenom: ' Amine ',  
nom: ' JENDOUBI '  
}; 
function formatName(user) {
  return user.prenom + ' ' + user.nom;
  
}
function disBonjour(user) {
  return(user.prenom === "Amine")?( <h1>Bonjour {formatName(user)} !</h1>):(<h1>Bonjour inconnus !</h1>);
}
var myStyle = {
  fontSize: 100,
  color: '#FF0000'
}
const number = [1, 2, 3, 4, 5];
const doubled = number.map((number) =>number * 2);
const listitems = number.map((number,index) =><li key={index}>{number}</li>);
const maxValue = number.reduce((a,b)=>Math.max(a,b));
const tab=number.filter(v=>v%2==0).map(v=><li>{v*v}</li>);


  return (
    <>
      <div style={{ padding: '20px' }}>
      <h1 style={myStyle}>{disBonjour(user)}</h1>

      <h2>Variables simples :</h2>
      <p>x = {x}</p>
      <p>y = {y}</p>
      <p>z = {z}</p>
      {expression}

      <h2>bonjour</h2>
      {nom}
      {prenom}

      <h2>bonjour</h2>
      <p>{formatName(user)}</p>

      <h2>Manipulations de liste :</h2>
      <p>Doubled: {doubled.join(", ")}</p>

      <p>Liste originale :</p>
      <ul>{listitems}</ul>

      <p>Valeur max: {maxValue}</p>

      <p>Valeur paires au carré :</p>
      <ul>{tab}</ul>
    </div>
        
    </>
  )
}

export default App

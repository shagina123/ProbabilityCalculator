import React from 'react';
import logo from './logo.svg';
import './App.css';
import ProbabilityCalculator from './components/ProbabilityCalculator';

function App() {
  return (
    <div className="App">
      <header className="App-header">
        <img src={logo} className="App-logo" alt="logo" />
      
      </header>
      <div>
        <ProbabilityCalculator/>
      </div>
    </div>
  );
}

export default App;

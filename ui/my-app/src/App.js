import logo from './logo.svg';
import './App.css';



function App() {

  const [form, setForm] = useState({
    localSalesCount: 0,
    foreignSalesCount: 0,
    averageSaleAmount: 0
  });
  const [result, setResult] = useState(null);
  
  const handleSubmit = async (e) => {
    e.preventDefault();
    const response = await fetch('http://localhost:5000/Commision', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({
        localSalesCount: Number(form.localSalesCount),
        foreignSalesCount: Number(form.foreignSalesCount),
        averageSaleAmount: Number(form.averageSaleAmount)
      })
    });
    const data = await response.json();
    setResult(data);

  };

  const totalFcamaraCommission = 50;
  const totalCompetitorCommission = 10;
  return (
    <div className="App">
      <header className="App-header">
        <div>
        </div>
        <form action={handleSubmit}>
          <label for="localSalesCount">Local Sales Count</label>  
          <input name="localSalesCount" /><br />

          <label for="foreignSalesCount">Foreign Sales Count</label>  
          <input name="foreignSalesCount" /><br />
          
          <label for="averageSaleAmount">Average Sale Amount</label>  
          <input name="averageSaleAmount" /><br />

          <button type="submit">Calculate</button>
        </form>
      </header>

      <div>
        <h3>Results</h3>
        <p>Total FCamara commission: {totalFcamaraCommission}</p>
        <p>Total FCamara commission: {totalCompetitorCommission}</p>
      </div>
    </div>
  );
}

export default App;

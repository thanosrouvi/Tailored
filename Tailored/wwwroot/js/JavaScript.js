const citySearch = document.getElementById('city-search');
const startDate = document.getElementById('start-date');
const endDate = document.getElementById('end-date');
const numPeople = document.getElementById('num-people');
const searchButton = document.getElementById('search-button');
const resultsContainer = document.querySelector('.results-container');

searchButton.addEventListener('click', () => {
    const city = citySearch.value;
    const checkIn = startDate.value;
    const checkOut = endDate.value;
    const guests = numPeople.value;

    // Fetch hotel data based on the search criteria
    // (e.g., using an API or local data)
    fetchHotelData(city, checkIn, checkOut, guests)
        .then(data => {
            // Display the results in the results container
            displayResults(data);
        })
        .catch(error => {
            console.error('Error fetching data:', error);
            // Display an error message to the user
        });
});

// Example function to fetch hotel data (replace with your actual implementation)
function fetchHotelData(city, checkIn, checkOut, guests) {
    // Replace with your API call or data fetching logic
    return fetch(`https://api.example.com/hotels?city=${city}&checkIn=${checkIn}&checkOut=${checkOut}&guests=${guests}`)
        .then(response => response.json());
}

// Example function to display hotel results
function displayResults(hotels) {
    resultsContainer.innerHTML = ''; // Clear previous results
    hotels.forEach(hotel => {
        const hotelElement = document.createElement('div');
        hotelElement.innerHTML = `
            <h2>${hotel.name}</h2>
            <p>${hotel.address}</p>
            <p>Price: ${hotel.price}</p>
        `;
        resultsContainer.appendChild(hotelElement);
    });
}

document.getElementById('roomPreferences').addEventListener('submit', function (event) {
    event.preventDefault(); // Prevent default form submission

    // Get form data
    const roomName = document.getElementById('roomName').value;
    const roomId = document.getElementById('roomId').value;
    const availability = document.getElementById('availability').value;
    // ... other features (roomSize, view, breakfast, etc.)

    // Create a JavaScript object to store room data
    const roomData = {
        name: roomName,
        id: roomId,
        available: availability,
        // ... other features
    };

    // Send the room data to the server (e.g., using AJAX or a form submission)
    // For example, using Fetch API:
    fetch('/create-room', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(roomData)
    })
        .then(response => response.json())
        .then(data => {
            // Handle the server response (e.g., display success message, redirect)
            console.log(data);
        })
        .catch(error => {
            console.error('Error creating room:', error);
            // Display an error message to the user
        });
});
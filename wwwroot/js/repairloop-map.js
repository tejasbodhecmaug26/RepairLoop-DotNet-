document.addEventListener("DOMContentLoaded", function () {

    const mapElement = document.getElementById("repairMap");
    const latInput = document.getElementById("Latitude");
    const lngInput = document.getElementById("Longitude");
    const locationButton =
        document.getElementById("useCurrentLocation");
    const message =
        document.getElementById("locationMessage");

    if (!mapElement || !latInput || !lngInput)
        return;

    let map = null;
    let marker = null;

    function readCoordinates() {

        if (!latInput.value.trim() ||
            !lngInput.value.trim())
            return null;

        const lat = Number(latInput.value);
        const lng = Number(lngInput.value);

        if (!Number.isFinite(lat) ||
            !Number.isFinite(lng) ||
            lat < -90 || lat > 90 ||
            lng < -180 || lng > 180)
            return null;

        return [lat, lng];
    }

    function setLocation(lat, lng, moveMap) {

        latInput.value = lat.toFixed(6);
        lngInput.value = lng.toFixed(6);

        if (map) {

            if (marker)
                marker.setLatLng([lat, lng]);
            else
                marker = L.marker([lat, lng]).addTo(map);

            marker.bindPopup("Selected location");

            if (moveMap)
                map.setView([lat, lng], 14);
        }

        message.textContent = "Location selected successfully.";
    }

    const initialLocation = readCoordinates();

    if (typeof L !== "undefined") {

        map = L.map("repairMap")
            .setView(
                initialLocation || [18.5204, 73.8567],
                initialLocation ? 13 : 11
            );

        L.tileLayer(
            "https://tile.openstreetmap.org/{z}/{x}/{y}.png",
            {
                maxZoom: 19,
                attribution:
                    '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap contributors</a>'
            }
        ).addTo(map);

        map.on("click", function (event) {

            setLocation(
                event.latlng.lat,
                event.latlng.lng,
                false
            );
        });

        const points = [];

        if (initialLocation) {

            setLocation(
                initialLocation[0],
                initialLocation[1],
                false
            );

            points.push(initialLocation);
        }

        document.querySelectorAll("[data-shop-lat]")
            .forEach(function (element) {

                const lat = Number(element.dataset.shopLat);
                const lng = Number(element.dataset.shopLng);

                if (!Number.isFinite(lat) ||
                    !Number.isFinite(lng))
                    return;

                const popup = document.createElement("span");

                popup.textContent = element.dataset.shopName;

                L.circleMarker([lat, lng], {
                    radius: 9,
                    color: "#198754",
                    fillOpacity: 0.85
                })
                    .addTo(map)
                    .bindPopup(popup);

                points.push([lat, lng]);
            });

        if (points.length > 1) {

            map.fitBounds(L.latLngBounds(points), {
                padding: [30, 30],
                maxZoom: 14
            });
        }
    }
    else {

        message.textContent =
            "Map unavailable. You can enter coordinates manually.";
    }

    locationButton.addEventListener("click", function () {

        if (!navigator.geolocation) {

            message.textContent =
                "Geolocation is not supported.";

            return;
        }

        message.textContent = "Detecting your location...";

        navigator.geolocation.getCurrentPosition(

            function (position) {

                setLocation(
                    position.coords.latitude,
                    position.coords.longitude,
                    true
                );
            },

            function () {

                message.textContent =
                    "Location unavailable. Select on map or enter coordinates.";
            },

            {
                enableHighAccuracy: true,
                timeout: 10000,
                maximumAge: 0
            }

        );
    });

    function updateManualLocation() {

        const coordinates = readCoordinates();

        if (coordinates)
            setLocation(coordinates[0], coordinates[1], true);
        else if (map && marker) {

            map.removeLayer(marker);
            marker = null;
        }
    }

    latInput.addEventListener("change", updateManualLocation);
    lngInput.addEventListener("change", updateManualLocation);

});
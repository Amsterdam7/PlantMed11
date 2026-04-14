document.addEventListener("DOMContentLoaded", () => {
    const counters = document.querySelectorAll(".counter");

    counters.forEach(counter => {
        const rawTarget = counter.getAttribute("data-target");
        const target = Number(rawTarget);

        if (isNaN(target)) {
            console.warn("Invalid counter target:", rawTarget);
            return;
        }

        let current = 0;
        const increment = Math.max(1, Math.ceil(target / 100));

        const animate = () => {
            current += increment;

            if (current >= target) {
                counter.textContent = target;
                return;
            }

            counter.textContent = current;
            requestAnimationFrame(animate);
        };

        animate();
    });
});


function animateCounter(el, target, duration = 1600) {
    let start = null;

    const step = ts => {
        if (!start) start = ts;
        const p = Math.min((ts - start) / duration, 1);
        const eased = 1 - Math.pow(1 - p, 4);
        el.textContent = Math.round(eased * target);

        if (p < 1) {
            requestAnimationFrame(step);
        } else {
            el.textContent = target;
        }
    };

    requestAnimationFrame(step);
}

setTimeout(() => {
    document.querySelectorAll('.counter').forEach(el => {
        animateCounter(el, +el.dataset.target);
    });
}, 250);


options: {
    animation: {
        animateRotate: true,
            duration: 1400,
                easing: "easeOutQuart"
    }
}


options: {
    animation: {
        duration: 1200,
            easing: "easeOutBack",
                delay: (ctx) => ctx.dataIndex * 150
    }
}


options: {
    animation: {
        duration: 1600,
            easing: "easeInOutQuart"
    }
}


const pulsingPointPlugin = {
    id: 'pulsingPoint',
    afterDatasetsDraw(chart) {
        if (chart.config.type !== 'line') return;

        const ctx = chart.ctx;
        const meta = chart.getDatasetMeta(0);
        const last = meta.data[meta.data.length - 1];
        if (!last) return;

        const { x, y } = last.getProps(["x", "y"], true);
        const pulse = 1 + Math.abs(Math.sin(Date.now() / 450)) * 0.35;

        ctx.save();

        ctx.beginPath();
        ctx.arc(x, y, 8 * pulse, 0, Math.PI * 2);
        ctx.fillStyle = `rgba(124,243,208,${0.10 / pulse})`;
        ctx.fill();

        ctx.beginPath();
        ctx.arc(x, y, 4.5, 0, Math.PI * 2);
        ctx.fillStyle = LIGHT;
        ctx.shadowColor = LIGHT;
        ctx.shadowBlur = 12;
        ctx.fill();

        ctx.restore();
    }
};

const activityChart = new Chart(lineCanvas, {
    setInterval(() => {
    activityChart.draw();
}, 90);

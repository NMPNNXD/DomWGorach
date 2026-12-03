package com.example.domek_w_grach

import android.os.Bundle
import android.widget.Button
import android.widget.TextView
import androidx.activity.ComponentActivity

class MainActivity : ComponentActivity() {

    private var likesCount: Int = 0

    private lateinit var likesTextView: TextView
    private lateinit var likeButton: Button
    private lateinit var deleteButton: Button
    private lateinit var saveButton: Button

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_main)

        initViews()
        setupListeners()
        updateLikesDisplay()
    }

    private fun initViews() {
        likesTextView = findViewById(R.id.likesTextView)
        likeButton = findViewById(R.id.likeButton)
        deleteButton = findViewById(R.id.deleteButton)
        saveButton = findViewById(R.id.saveButton)
    }

    private fun setupListeners() {
        likeButton.setOnClickListener {
            incrementLikes()
        }

        deleteButton.setOnClickListener {
            decrementLikes()
        }

        saveButton.setOnClickListener {
            // Przycisk "ZAPISZ"
        }
    }

    private fun incrementLikes() {
        likesCount++
        updateLikesDisplay()
    }

    private fun decrementLikes() {
        if (likesCount > 0) {
            likesCount--
        }
        updateLikesDisplay()
    }

    private fun updateLikesDisplay() {
        likesTextView.text = "$likesCount polubień"
    }
}
